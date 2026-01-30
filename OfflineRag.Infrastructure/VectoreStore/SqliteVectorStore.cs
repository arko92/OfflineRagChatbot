using Microsoft.Data.Sqlite;
using OfflineRag.Application.Interfaces;
using OfflineRag.Application.Models;
using OfflineRag.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRag.Infrastructure.VectoreStore
{
    /// <summary>
    /// SQLite-backed implementation of <see cref="IVectorStore"/> for Phase 0.
    /// Stores chunks and embeddings locally and performs in-process cosine similarity search.
    /// </summary>
    /// <remarks>
    /// This is intentionally simple for MVP:
    /// - Reads all embeddings (sufficient for small MVP datasets)
    /// - Computes cosine similarity in-process
    /// 
    /// Phase 1+ can optimize with caching, pruning, or a dedicated vector DB.
    /// </remarks>
    public sealed class SqliteVectorStore : IVectorStore
    {
        private readonly string _connectionString;

        public SqliteVectorStore(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null/empty.", nameof(connectionString));

            _connectionString = connectionString;
        }

        /// <summary>
        /// Inserts or updates a chunk record keyed by chunk_id.
        /// Ensures idempotency (same chunk_id does not create duplicates).
        /// </summary>
        public async Task UpsertAsync(TextChunk chunk, float[] embedding, CancellationToken ct = default)
        {
            // Validation of chunk and embedding
            ArgumentNullException.ThrowIfNull(chunk);
            ArgumentNullException.ThrowIfNull(embedding);

            // Prepare embedding as BLOB using serializer
            var blob = EmbeddingSerializer.ToBytes(embedding);

            // Setup connection to SQLite
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(ct);

            // Update table with values
            // The ON CONFLICT clause ensures idempotency by updating the existing row
            // if a conflict occurs on the chunk_id column. This prevents duplicate entries
            // and updates the row with the new values provided in the INSERT statement.
            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            INSERT INTO chunks (chunk_id, doc_id, page, start_offset, end_offset, text, embedding)
            VALUES ($chunk_id, $doc_id, $page, $start_offset, $end_offset, $text, $embedding)
        
            ON CONFLICT(chunk_id) DO UPDATE SET
                doc_id = excluded.doc_id,
                page = excluded.page,
                start_offset = excluded.start_offset,
                end_offset = excluded.end_offset,
                text = excluded.text,
                embedding = excluded.embedding;
            """;

            cmd.Parameters.AddWithValue("$chunk_id", chunk?.ChunkId?.Value);
            cmd.Parameters.AddWithValue("$doc_id", chunk?.DocumentId?.Value);
            cmd.Parameters.AddWithValue("$page", chunk?.ChunkMetadata?.PageNumber);
            cmd.Parameters.AddWithValue("$start_offset", chunk?.ChunkMetadata?.StartOffset);
            cmd.Parameters.AddWithValue("$end_offset", chunk?.ChunkMetadata?.EndOffset);
            cmd.Parameters.AddWithValue("$text", chunk?.ChunkText);
            cmd.Parameters.Add("$embedding", SqliteType.Blob).Value = blob;

            await cmd.ExecuteNonQueryAsync(ct);
        }

        /// <summary>
        /// Returns the top-k most similar chunks to the query embedding using cosine similarity.
        /// </summary>
        /// Executes the SQL query to retrieve all rows from the `chunks` table, processes each row,
        /// and calculates the cosine similarity between the query embedding and the chunk embedding.
        /// </summary>
        /// <remarks>
        /// The process includes:
        /// 1. Executing the SQL query to fetch all rows from the `chunks` table.
        /// 2. Iterating through each row using a data reader.
        /// 3. Extracting chunk metadata, text, and embedding from the current row.
        /// 4. Deserializing the embedding from a BLOB to a float array.
        /// 5. Normalizing the embedding and computing its cosine similarity with the query embedding.
        /// 6. Creating a `TextChunk` object with the extracted metadata and text.
        /// 7. Wrapping the chunk and similarity score in a `VectorSearchResult` object.
        /// 8. Adding the result to the list of search results.
        /// </remarks>
        public async Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
            float[] queryEmbedding,
            int topK,
            CancellationToken ct = default)
        {
            // Validation for the query embedding and the preffered topK matches
            ArgumentNullException.ThrowIfNull(queryEmbedding);
            if (topK <= 0) throw new ArgumentOutOfRangeException(nameof(topK), "topK must be > 0.");

            // Normalize query once.
            var q = Normalize(queryEmbedding);

            // Initializing the vector search result list
            var results = new List<VectorSearchResult>(capacity: topK);

            // Setup SQLite connection
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(ct);

            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            SELECT chunk_id, doc_id, page, start_offset, end_offset, text, embedding
            FROM chunks;
            """;

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var chunkId = new ChunkId(reader.GetString(0));
                var docId = new DocumentId(reader.GetString(1));
                var page = reader.GetInt32(2);
                var start = reader.GetInt32(3);
                var end = reader.GetInt32(4);
                var text = reader.GetString(5);

                var blob = (byte[])reader["embedding"];
                var emb = EmbeddingSerializer.FromBytes(blob);

                var score = CosineSimilarity(q, Normalize(emb));

                var metadata = new ChunkMetadata(pageNumber: page, startOffset: start, endOffset: end);
                var chunk = new TextChunk(chunkId, docId, metadata, text);

                results.Add(new VectorSearchResult(chunk, score));
            }

            // Order by similarity descending and take topK.
            return results
                .OrderByDescending(r => r.Score)
                .Take(topK)
                .ToList();
        }

        /// <summary>
        /// Normalizes a vector to have a unit length (magnitude of 1).
        /// </summary>
        /// <param name="v">The input vector to normalize.</param>
        /// <returns>A new vector with the same direction as the input but with a magnitude of 1.</returns>
        private static float[] Normalize(float[] v)
        {
            double sumSq = 0;
            for (int i = 0; i < v.Length; i++) sumSq += v[i] * v[i];

            var norm = Math.Sqrt(sumSq);
            if (norm == 0) return v.ToArray();

            var result = new float[v.Length];
            for (int i = 0; i < v.Length; i++) result[i] = (float)(v[i] / norm);
            return result;
        }

        /// <summary>
        /// Calculates the cosine similarity between two vectors.
        /// </summary>
        /// <param name="a">The first vector.</param>
        /// <param name="b">The second vector.</param>
        /// <returns>The cosine similarity score as a double.</returns>
        /// <remarks>
        /// Cosine similarity is computed as the dot product of the two vectors divided by the product of their magnitudes.
        /// This implementation assumes the vectors are already normalized, so it only calculates the dot product.
        /// </remarks>
        private static double CosineSimilarity(float[] a, float[] b)
        {
            var len = Math.Min(a.Length, b.Length);
            double dot = 0;
            for (int i = 0; i < len; i++) dot += a[i] * b[i];
            return dot;
        }
    }
}

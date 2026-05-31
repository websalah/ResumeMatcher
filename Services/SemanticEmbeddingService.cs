using ServiceContracts;
using System;
using System.IO;
using System.Linq;
using SentenceTransformersCSharp;

namespace Services
{
    public class SemanticEmbeddingService : ISemanticEmbeddingService, IDisposable
    {
        private readonly AllMiniLmL6V2Embedder _embedder;

        public SemanticEmbeddingService()
        {
            string modelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model");
            
            try 
            {
                _embedder = new AllMiniLmL6V2Embedder(modelPath);
            }
            catch
            {
                _embedder = new AllMiniLmL6V2Embedder();
            }
        }

        public float[] GenerateEmbedding(string text)
        {
            return GetAverageEmbedding(text);
        }

        public float[][] GenerateEmbeddings(string[] texts)
        {
            if (texts == null || texts.Length == 0)
                return new float[0][];

            // Map each text to its chunk-averaged embedding
            return texts.Select(t => GetAverageEmbedding(t)).ToArray();
        }

        private float[] GetAverageEmbedding(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new float[384];

            var words = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            
            // 350 words is extremely safe for a 512 token limit
            if (words.Length <= 350)
            {
                return _embedder.GenerateEmbedding(text).ToArray();
            }

            int chunkSize = 350;
            int numChunks = (int)Math.Ceiling((double)words.Length / chunkSize);
            float[] avgEmbedding = new float[384];
            
            for (int i = 0; i < numChunks; i++)
            {
                var chunkWords = words.Skip(i * chunkSize).Take(chunkSize);
                string chunkText = string.Join(" ", chunkWords);
                
                float[] chunkEmb = _embedder.GenerateEmbedding(chunkText).ToArray();
                
                for (int j = 0; j < 384; j++)
                {
                    avgEmbedding[j] += chunkEmb[j];
                }
            }
            
            for (int j = 0; j < 384; j++)
            {
                avgEmbedding[j] /= numChunks;
            }
            
            return avgEmbedding;
        }

        public double CosineSimilarity(float[] vectorA, float[] vectorB)
        {
            if (vectorA == null || vectorB == null || vectorA.Length != vectorB.Length)
                throw new ArgumentException("Vectors must be non-null and of the same length.");

            double dotProduct = 0.0;
            double normA = 0.0;
            double normB = 0.0;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                normA += Math.Pow(vectorA[i], 2);
                normB += Math.Pow(vectorB[i], 2);
            }

            if (normA == 0 || normB == 0)
                return 0.0;

            return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }

        public void Dispose()
        {
            _embedder?.Dispose();
        }
    }
}

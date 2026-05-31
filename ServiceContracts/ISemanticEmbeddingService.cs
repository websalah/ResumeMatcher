using System.Collections.Generic;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for generating semantic embeddings and calculating similarity
    /// </summary>
    public interface ISemanticEmbeddingService
    {
        /// <summary>
        /// Generates a semantic embedding vector for a given text
        /// </summary>
        /// <param name="text">The text to encode</param>
        /// <returns>Returns a dense float array representing the semantic meaning</returns>
        float[] GenerateEmbedding(string text);

        /// <summary>
        /// Generates semantic embedding vectors for multiple texts efficiently
        /// </summary>
        /// <param name="texts">List of texts to encode</param>
        /// <returns>Returns an array of dense float arrays</returns>
        float[][] GenerateEmbeddings(string[] texts);

        /// <summary>
        /// Calculates the cosine similarity between two embedding vectors
        /// </summary>
        /// <param name="vectorA">First embedding vector</param>
        /// <param name="vectorB">Second embedding vector</param>
        /// <returns>Returns the cosine similarity score between -1 and 1</returns>
        double CosineSimilarity(float[] vectorA, float[] vectorB);
    }
}

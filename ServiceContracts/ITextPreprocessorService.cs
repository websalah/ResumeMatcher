using System.Collections.Generic;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for preprocessing raw text into tokens
    /// </summary>
    public interface ITextPreprocessorService
    {
        /// <summary>
        /// Preprocesses raw text by tokenizing, lowering case, removing stop words and punctuation
        /// </summary>
        /// <param name="rawText">The raw text to preprocess</param>
        /// <returns>Returns a list of cleaned tokens</returns>
        List<string> Preprocess(string? rawText);
    }
}

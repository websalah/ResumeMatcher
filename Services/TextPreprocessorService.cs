using ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Services
{
    public class TextPreprocessorService : ITextPreprocessorService
    {
        //common English stop words to filter out
        private static readonly HashSet<string> _stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "a", "an", "the", "and", "or", "but", "is", "are", "was", "were",
            "be", "been", "being", "have", "has", "had", "do", "does", "did",
            "will", "would", "could", "should", "may", "might", "shall",
            "can", "need", "dare", "ought", "used", "to", "of", "in", "for",
            "on", "with", "at", "by", "from", "as", "into", "through",
            "during", "before", "after", "above", "below", "between",
            "out", "off", "over", "under", "again", "further", "then",
            "once", "here", "there", "when", "where", "why", "how", "all",
            "both", "each", "few", "more", "most", "other", "some", "such",
            "no", "nor", "not", "only", "own", "same", "so", "than", "too",
            "very", "just", "because", "about", "up", "it", "its", "i",
            "me", "my", "myself", "we", "our", "ours", "ourselves", "you",
            "your", "yours", "yourself", "yourselves", "he", "him", "his",
            "himself", "she", "her", "hers", "herself", "they", "them",
            "their", "theirs", "themselves", "what", "which", "who", "whom",
            "this", "that", "these", "those", "am", "if", "while", "also",
            "until", "against", "down", "any", "ever", "per", "via",
            "etc", "e.g", "i.e", "vs", "including", "within", "without"
        };

        public List<string> Preprocess(string? rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return new List<string>();
            }

            //convert to lowercase
            string text = rawText.ToLowerInvariant();

            //remove punctuation and special characters, keep letters, digits, and spaces
            text = Regex.Replace(text, @"[^a-z0-9\s]", " ");

            //split into tokens by whitespace
            string[] tokens = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            //filter out stop words and short tokens (less than 2 characters)
            List<string> result = tokens
                .Where(token => token.Length >= 2 && !_stopWords.Contains(token))
                .ToList();

            return result;
        }
    }
}

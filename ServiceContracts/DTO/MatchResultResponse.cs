using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class that is used as return type for the matching operation
    /// </summary>
    public class MatchResultResponse
    {
        public double SimilarityScore { get; set; }
        public string? SimilarityPercentage { get; set; }
        public List<string> MatchingKeywords { get; set; } = new List<string>();
        public List<string> MissingKeywords { get; set; } = new List<string>();
        public List<KeywordDetail> KeywordDetails { get; set; } = new List<KeywordDetail>();
        public string? ResumeFileName { get; set; }
        public int ResumeWordCount { get; set; }
        public int JobDescriptionWordCount { get; set; }
        public DateTime AnalyzedAt { get; set; } = DateTime.Now;
    }
}

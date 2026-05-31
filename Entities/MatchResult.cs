using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    /// <summary>
    /// Domain model for a resume-job match result
    /// </summary>
    public class MatchResult
    {
        public Guid MatchResultID { get; set; }
        public Guid ResumeID { get; set; }
        public Guid JobDescriptionID { get; set; }
        public double SimilarityScore { get; set; }
        public List<string> MatchingKeywords { get; set; } = new List<string>();
        public List<string> MissingKeywords { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

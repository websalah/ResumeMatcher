using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// Represents a single keyword with its TF-IDF score and match status
    /// </summary>
    public class KeywordDetail
    {
        public string? Keyword { get; set; }
        public double ResumeScore { get; set; }
        public double JobDescriptionScore { get; set; }
        public bool IsMatching { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    /// <summary>
    /// Domain model for an uploaded resume
    /// </summary>
    public class Resume
    {
        public Guid ResumeID { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? ExtractedText { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}

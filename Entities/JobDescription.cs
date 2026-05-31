using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    /// <summary>
    /// Domain model for a job description
    /// </summary>
    public class JobDescription
    {
        public Guid JobDescriptionID { get; set; }
        public string? RawText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

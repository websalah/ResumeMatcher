using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class for submitting a job description
    /// </summary>
    public class JobDescriptionRequest
    {
        [Required(ErrorMessage = "Job description can't be blank")]
        public string? JobDescriptionText { get; set; }
    }
}

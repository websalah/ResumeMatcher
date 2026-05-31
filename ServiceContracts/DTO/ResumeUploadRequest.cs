using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class for uploading a resume file
    /// </summary>
    public class ResumeUploadRequest
    {
        [Required(ErrorMessage = "Please upload a resume file")]
        public IFormFile? ResumeFile { get; set; }
    }
}

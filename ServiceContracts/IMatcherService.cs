using ServiceContracts.DTO;
using System.IO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for orchestrating the full resume matching pipeline
    /// </summary>
    public interface IMatcherService
    {
        /// <summary>
        /// Performs a full match between a resume file and a job description
        /// </summary>
        /// <param name="resumeStream">The resume file stream</param>
        /// <param name="fileName">The original file name of the resume</param>
        /// <param name="jobDescriptionText">The job description text</param>
        /// <returns>Returns the match result including score, matching and missing keywords</returns>
        MatchResultResponse Match(Stream resumeStream, string? fileName, string? jobDescriptionText);
    }
}

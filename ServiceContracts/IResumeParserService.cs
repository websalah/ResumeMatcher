using ServiceContracts.Enums;
using System.IO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for extracting text from resume files
    /// </summary>
    public interface IResumeParserService
    {
        /// <summary>
        /// Extracts text content from a resume file stream
        /// </summary>
        /// <param name="fileStream">The file stream to read from</param>
        /// <param name="fileType">The type of file (Pdf or Docx)</param>
        /// <returns>Returns the extracted text content as a string</returns>
        string ExtractText(Stream fileStream, FileTypeOptions fileType);
    }
}

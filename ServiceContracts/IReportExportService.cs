using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for exporting match results to PDF
    /// </summary>
    public interface IReportExportService
    {
        /// <summary>
        /// Exports a match result to a PDF document
        /// </summary>
        /// <param name="matchResult">The match result to export</param>
        /// <returns>Returns the PDF file as a byte array</returns>
        byte[] ExportToPdf(MatchResultResponse? matchResult);
    }
}

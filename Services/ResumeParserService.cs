using ServiceContracts;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using DocumentFormat.OpenXml.Packaging;

namespace Services
{
    public class ResumeParserService : IResumeParserService
    {
        public string ExtractText(Stream fileStream, FileTypeOptions fileType)
        {
            //Validation: fileStream can't be null
            if (fileStream == null)
            {
                throw new ArgumentNullException(nameof(fileStream));
            }

            return fileType switch
            {
                FileTypeOptions.Pdf => ExtractFromPdf(fileStream),
                FileTypeOptions.Docx => ExtractFromDocx(fileStream),
                _ => throw new ArgumentException("Unsupported file type")
            };
        }

        private string ExtractFromPdf(Stream fileStream)
        {
            //copy to memory stream for PdfPig compatibility
            using var memoryStream = new MemoryStream();
            fileStream.CopyTo(memoryStream);
            memoryStream.Position = 0;

            var sb = new StringBuilder();
            using (var document = PdfDocument.Open(memoryStream))
            {
                foreach (var page in document.GetPages())
                {
                    sb.AppendLine(page.Text);
                }
            }
            return sb.ToString();
        }

        private string ExtractFromDocx(Stream fileStream)
        {
            //copy to memory stream for OpenXml compatibility
            using var memoryStream = new MemoryStream();
            fileStream.CopyTo(memoryStream);
            memoryStream.Position = 0;

            var sb = new StringBuilder();
            using (var document = WordprocessingDocument.Open(memoryStream, false))
            {
                var body = document.MainDocumentPart?.Document?.Body;
                if (body != null)
                {
                    sb.Append(body.InnerText);
                }
            }
            return sb.ToString();
        }
    }
}

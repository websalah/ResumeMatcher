using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ServiceContracts;
using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ReportExportService : IReportExportService
    {
        public byte[] ExportToPdf(MatchResultResponse? matchResult)
        {
            //Validation: matchResult can't be null
            if (matchResult == null)
            {
                throw new ArgumentNullException(nameof(matchResult));
            }

            //set QuestPDF license type
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Black));

                    //header
                    page.Header().Column(column =>
                    {
                        column.Item().Text("Resume Match Report")
                            .FontSize(22).Bold().FontColor(Colors.Black);
                        column.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Black);
                    });

                    //content
                    page.Content().PaddingVertical(15).Column(column =>
                    {
                        //match score section
                        column.Item().PaddingBottom(10).Text($"Match Score: {matchResult.SimilarityPercentage}")
                            .FontSize(18).Bold();

                        column.Item().PaddingBottom(5).Text($"Resume: {matchResult.ResumeFileName}")
                            .FontSize(10);
                        column.Item().PaddingBottom(5).Text($"Resume Words: {matchResult.ResumeWordCount} | Job Description Words: {matchResult.JobDescriptionWordCount}")
                            .FontSize(10);

                        column.Item().PaddingVertical(10).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                        //matching keywords section
                        column.Item().PaddingBottom(5).Text("Matching Keywords")
                            .FontSize(14).Bold();

                        if (matchResult.MatchingKeywords.Count > 0)
                        {
                            column.Item().PaddingBottom(10).Text(string.Join(", ", matchResult.MatchingKeywords))
                                .FontSize(10);
                        }
                        else
                        {
                            column.Item().PaddingBottom(10).Text("No matching keywords found.")
                                .FontSize(10).Italic();
                        }

                        //missing keywords section
                        column.Item().PaddingBottom(5).Text("Missing Keywords")
                            .FontSize(14).Bold();

                        if (matchResult.MissingKeywords.Count > 0)
                        {
                            column.Item().PaddingBottom(10).Text(string.Join(", ", matchResult.MissingKeywords))
                                .FontSize(10);
                        }
                        else
                        {
                            column.Item().PaddingBottom(10).Text("No missing keywords - great match!")
                                .FontSize(10).Italic();
                        }

                        column.Item().PaddingVertical(10).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                        //keyword details table
                        column.Item().PaddingBottom(5).Text("Keyword Details")
                            .FontSize(14).Bold();

                        //table header
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1.5f);
                            });

                            //header row
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Black).Padding(5)
                                    .Text("Keyword").FontSize(10).Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Black).Padding(5)
                                    .Text("Resume Score").FontSize(10).Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Black).Padding(5)
                                    .Text("JD Score").FontSize(10).Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Black).Padding(5)
                                    .Text("Status").FontSize(10).Bold().FontColor(Colors.White);
                            });

                            //data rows (top 30 keywords)
                            var topKeywords = matchResult.KeywordDetails.Take(30);
                            foreach (var keyword in topKeywords)
                            {
                                var bgColor = keyword.IsMatching ? Colors.White : Colors.Grey.Lighten3;

                                table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4)
                                    .Text(keyword.Keyword).FontSize(9);
                                table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4)
                                    .Text(keyword.ResumeScore.ToString("F4")).FontSize(9);
                                table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4)
                                    .Text(keyword.JobDescriptionScore.ToString("F4")).FontSize(9);
                                table.Cell().Background(bgColor).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4)
                                    .Text(keyword.IsMatching ? "Match" : "Missing").FontSize(9);
                            }
                        });
                    });

                    
                });
            });

            return document.GeneratePdf();
        }
    }
}

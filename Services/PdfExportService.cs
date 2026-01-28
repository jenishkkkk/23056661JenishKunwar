using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Dailyupdate.Models;

namespace Dailyupdate.Services
{
    public class PdfExportService
    {
        public byte[] GenerateJournalPdf(List<JournalEntry> entries, string title = "My Journal Export")
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text(title)
                        .SemiBold().FontSize(24).FontColor(QuestPDF.Helpers.Colors.Blue.Darken2);

                    page.Content()
                        .PaddingVertical(10)
                        .Column(column =>
                        {
                            foreach (var entry in entries)
                            {
                                column.Item().PaddingBottom(20).Column(c => 
                                {
                                    c.Item().Text(t =>
                                    {
                                        t.Span(entry.Title).Bold().FontSize(16);
                                        t.Span($"  •  {entry.CreatedDate:MMM d, yyyy}").FontColor(QuestPDF.Helpers.Colors.Grey.Lighten1).FontSize(10);
                                    });

                                    if (!string.IsNullOrEmpty(entry.Mood))
                                    {
                                        c.Item().Text($"Mood: {entry.Mood}").FontSize(10).FontColor(QuestPDF.Helpers.Colors.Grey.Darken2);
                                    }

                                    c.Item().PaddingTop(5).Text(entry.Content);

                                    if (entry.Tags != null && entry.Tags.Any())
                                    {
                                        var tags = string.Join(", ", entry.Tags.Select(t => t.Name));
                                        c.Item().PaddingTop(2).Text($"Tags: {tags}").FontSize(9).Italic().FontColor(QuestPDF.Helpers.Colors.Grey.Lighten1);
                                    }
                                    
                                    c.Item().PaddingTop(10).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten3);
                                });
                            }

                            if (!entries.Any())
                            {
                                column.Item().Text("No entries found to export.").Italic();
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateSingleEntryPdf(JournalEntry entry)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text(entry.Title)
                        .SemiBold().FontSize(24).FontColor(QuestPDF.Helpers.Colors.Blue.Darken2);

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Item().Text($"{entry.CreatedDate:MMM d, yyyy}").FontSize(14).FontColor(QuestPDF.Helpers.Colors.Grey.Darken2);

                            if (!string.IsNullOrEmpty(entry.Mood))
                            {
                                column.Item().PaddingTop(5).Text($"Mood: {entry.Mood}").FontSize(12).FontColor(QuestPDF.Helpers.Colors.Grey.Darken2);
                            }

                            if (entry.Tags != null && entry.Tags.Any())
                            {
                                var tags = string.Join(", ", entry.Tags.Select(t => t.Name));
                                column.Item().PaddingTop(5).Text($"Tags: {tags}").FontSize(10).Italic().FontColor(QuestPDF.Helpers.Colors.Grey.Lighten1);
                            }

                            column.Item().PaddingTop(20).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten3);

                            column.Item().PaddingTop(20).Text(entry.Content);
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Daily Update Journal");
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}

using System;
using System.IO;
using System.Text.RegularExpressions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using Colors = QuestPDF.Helpers.Colors;
using QuestPDF.Infrastructure;

namespace journal.Data
{
    public static class PdfExporter
    {
        public static string Export(JournalEntry entry, string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            var safeTitle = Slugify(string.IsNullOrWhiteSpace(entry.Title) ? "journal-entry" : entry.Title);
            var fileName = $"{DateTime.Now:yyyyMMdd_HHmm}-{safeTitle}.pdf";
            var path = Path.Combine(outputDir, fileName);

            var title = entry.Title ?? "Untitled";
            var created = entry.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            var updated = entry.UpdatedAt.HasValue ? entry.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            var primary = entry.PrimaryMood ?? "-";
            var secondary = entry.SecondaryMood ?? "-";
            var category = entry.Category ?? "-";
            var tags = entry.Tags ?? "-";
            var content = StripHtml(entry.Content ?? string.Empty);

            QuestPDF.Settings.License = LicenseType.Community;

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));

                    page.Header().Text(title).FontSize(20).SemiBold();

                    page.Content().Column(column =>
                    {
                        column.Spacing(6);
                        column.Item().Text($"Created: {created}    Updated: {updated}").FontSize(10).FontColor(Colors.Grey.Darken1);
                        column.Item().Text($"Primary Mood: {primary}");
                        column.Item().Text($"Secondary Moods: {secondary}");
                        column.Item().Text($"Category: {category}");
                        column.Item().Text($"Tags: {tags}");
                        column.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        column.Item().Text(content).LineHeight(1.25f);
                    });

                    page.Footer().AlignRight().Text($"Exported on {DateTime.Now:yyyy-MM-dd HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);
                });
            });

            doc.GeneratePdf(path);
            return path;
        }

        private static string Slugify(string input)
        {
            var invalid = Path.GetInvalidFileNameChars();
            foreach (var ch in invalid)
                input = input.Replace(ch, '-');
            input = input.Replace(' ', '-');
            return input;
        }

        private static string StripHtml(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var withBreaks = Regex.Replace(input, @"<\s*br\s*/?>", "\n", RegexOptions.IgnoreCase);
            withBreaks = Regex.Replace(withBreaks, @"</p>", "\n", RegexOptions.IgnoreCase);
            var withoutTags = Regex.Replace(withBreaks, @"<.*?>", string.Empty);
            return System.Net.WebUtility.HtmlDecode(withoutTags).Trim();
        }
    }
}

using System;
using System.IO;
using HtmlRenderer.PdfSharpCore;
using PdfSharpCore;
using PdfSharpCore.Pdf;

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

            var html = BuildHtml(entry);
            var doc = PdfGenerator.GeneratePdf(html, PageSize.A4, 40);
            doc.Save(path);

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

                private static string BuildHtml(JournalEntry entry)
                {
                        var title = System.Net.WebUtility.HtmlEncode(entry.Title ?? "Untitled");
                        var created = entry.CreatedAt.ToString("yyyy-MM-dd HH:mm");
                        var updated = entry.UpdatedAt.HasValue ? entry.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
                        var primary = System.Net.WebUtility.HtmlEncode(entry.PrimaryMood ?? "-");
                        var secondary = System.Net.WebUtility.HtmlEncode(entry.SecondaryMood ?? "-");
                        var category = System.Net.WebUtility.HtmlEncode(entry.Category ?? "-");
                        var tags = System.Net.WebUtility.HtmlEncode(entry.Tags ?? "-");
                        var contentHtml = entry.Content ?? string.Empty; // keep original HTML

                        return $@"<!doctype html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, Helvetica, sans-serif; font-size: 12pt; color: #222; }}
        h1 {{ font-size: 20pt; margin: 0 0 6px 0; }}
        .meta {{ color: #666; font-size: 10pt; margin-bottom: 10px; }}
        .block {{ margin-bottom: 10px; }}
        .label {{ font-weight: bold; }}
        .content {{ border: 1px solid #ccc; padding: 10px; }}
    </style>
    <title>{title}</title>
</head>
<body>
    <h1>{title}</h1>
    <div class='meta'>Created: {created} &nbsp;&nbsp; Updated: {updated}</div>
    <div class='block'><span class='label'>Primary Mood:</span> {primary}</div>
    <div class='block'><span class='label'>Secondary Moods:</span> {secondary}</div>
    <div class='block'><span class='label'>Category:</span> {category}</div>
    <div class='block'><span class='label'>Tags:</span> {tags}</div>
    <div class='content'>
        {contentHtml}
    </div>
    <div class='meta' style='text-align:right;'>Exported on {DateTime.Now:yyyy-MM-dd HH:mm}</div>
</body>
</html>";
                }
    }
}

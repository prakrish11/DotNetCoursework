using Journal.Models;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Journal.Services
{
    public class ExportService
    {
        public string GenerateHtmlReport(List<JournalEntry> entries, DateTime? startDate, DateTime? endDate)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><title>Journal Export</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: sans-serif; padding: 20px; }");
            sb.AppendLine(".entry { border-bottom: 1px solid #ccc; padding: 10px 0; page-break-inside: avoid; }");
            sb.AppendLine(".date { font-weight: bold; color: #555; }");
            sb.AppendLine(".title { font-size: 1.2em; margin: 5px 0; }");
            sb.AppendLine(".meta { font-size: 0.9em; color: #777; margin-bottom: 10px; }");
            sb.AppendLine(".Mood { margin-right: 10px; }");
            sb.AppendLine(".tags { font-style: italic; }");
            sb.AppendLine("</style></head><body>");
            
            sb.AppendLine($"<h1>Journal Export</h1>");
            if (startDate.HasValue && endDate.HasValue)
            {
                sb.AppendLine($"<p>From {startDate.Value:D} to {endDate.Value:D}</p>");
            }

            foreach (var entry in entries)
            {
                sb.AppendLine("<div class='entry'>");
                sb.AppendLine($"<div class='date'>{entry.Date:D}</div>");
                if (!string.IsNullOrEmpty(entry.Title)) sb.AppendLine($"<div class='title'>{entry.Title}</div>");
                
                sb.AppendLine("<div class='meta'>");
                sb.AppendLine($"<span class='mood'>Mood: {entry.PrimaryMood} {entry.SecondaryMoods}</span>");
                if (!string.IsNullOrEmpty(entry.Tags)) sb.AppendLine($"<span class='tags'>Tags: {entry.Tags}</span>");
                sb.AppendLine("</div>");

                sb.AppendLine("<div class='content'>");
                sb.AppendLine(entry.IsRichText ? entry.Content : $"<p>{entry.Content.Replace("\n", "<br/>")}</p>");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
            }

            sb.AppendLine("<script>window.print();</script>"); // Auto print
            sb.AppendLine("</body></html>");
            
            return sb.ToString();
        }
    }
}


using System.Globalization;
using System.Net;
using System.Text;
using api.Data;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("report")]
public class ReportController : ControllerBase
{
    private readonly IBookstoreRepository _repo;

    public ReportController(IBookstoreRepository repo)
    {
        _repo = repo;
    }

    [HttpGet("books")]
    public async Task<IActionResult> BooksHtml(CancellationToken ct)
    {
        var books = await _repo.GetAllAsync(ct);

        var sb = new StringBuilder();
        sb.AppendLine("<!doctype html>");
        sb.AppendLine("<html><head><meta charset=\"utf-8\"><title>Books</title></head><body>");
        sb.AppendLine("<table border=\"1\" cellspacing=\"0\" cellpadding=\"6\">");
        sb.AppendLine("<thead><tr><th>title</th><th>author</th><th>category</th><th>year</th><th>price</th></tr></thead>");
        sb.AppendLine("<tbody>");

        foreach (var b in books)
        {
            var authors = string.Join(", ", b.Authors);

            sb.Append("<tr>");
            sb.Append("<td>").Append(WebUtility.HtmlEncode(b.Title)).Append("</td>");
            sb.Append("<td>").Append(WebUtility.HtmlEncode(authors)).Append("</td>");
            sb.Append("<td>").Append(WebUtility.HtmlEncode(b.Category)).Append("</td>");
            sb.Append("<td>").Append(b.Year).Append("</td>");
            sb.Append("<td>").Append(b.Price.ToString(CultureInfo.InvariantCulture)).Append("</td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</tbody></table></body></html>");

        return Content(sb.ToString(), "text/html; charset=utf-8");
    }
}
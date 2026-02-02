using api.Data;
using api.Models;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.Configure<BookstoreXmlOptions>(builder.Configuration.GetSection("BookstoreXml"));
builder.Services.AddSingleton<IBookstoreRepository, BookstoreXmlRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapGet("/books", async (IBookstoreRepository repo, CancellationToken ct) =>
{
    var books = await repo.GetAllAsync(ct);
    return Results.Ok(books);
});

    app.MapGet("/books/{isbn}", async (string isbn, IBookstoreRepository repo, CancellationToken ct) =>
    {
        var book = await repo.GetByIsbnAsync(isbn, ct);
        return book is null ? Results.NotFound() : Results.Ok(book);
    });

    app.MapPost("/books", async (UpsertBookRequest req, IBookstoreRepository repo, CancellationToken ct) =>
    {
        if (string.IsNullOrWhiteSpace(req.Isbn))
            return Results.BadRequest("isbn is required.");

        var book = new Book(req.Isbn, req.Title, req.Lang, req.Authors ?? new(), req.Category, req.Year, req.Price);
        var ok = await repo.AddAsync(book, ct);
        return ok ? Results.Created($"/books/{book.Isbn}", book) : Results.Conflict("isbn already exists.");
    });

    app.MapPut("/books/{isbn}", async (string isbn, UpsertBookRequest req, IBookstoreRepository repo, CancellationToken ct) =>
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return Results.BadRequest("isbn is required.");

        var book = new Book(isbn, req.Title, req.Lang, req.Authors ?? new(), req.Category, req.Year, req.Price);
        var ok = await repo.UpdateAsync(isbn, book, ct);
        return ok ? Results.Ok(book) : Results.NotFound();
    });

    app.MapDelete("/books/{isbn}", async (string isbn, IBookstoreRepository repo, CancellationToken ct) =>
    {
        var ok = await repo.DeleteAsync(isbn, ct);
        return ok ? Results.NoContent() : Results.NotFound();
    });

    app.MapGet("/report/books", async (IBookstoreRepository repo, CancellationToken ct) =>
    {
        var books = await repo.GetAllAsync(ct);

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
        return Results.Text(sb.ToString(), "text/html; charset=utf-8");
    });

}

app.UseHttpsRedirection();




app.Run();


using api.Data;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("books")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookstoreRepository _repo;

    public BooksController(IBookstoreRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAll(CancellationToken ct)
    {
        var books = await _repo.GetAllAsync(ct);
        return Ok(books);
    }

    [HttpGet("{isbn}")]
    public async Task<ActionResult<Book>> GetByIsbn(string isbn, CancellationToken ct)
    {
        var book = await _repo.GetByIsbnAsync(isbn, ct);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] UpsertBookRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Isbn))
            return BadRequest("isbn is required.");

        var book = new Book(
            req.Isbn,
            req.Title,
            req.Lang,
            req.Authors ?? new(),
            req.Category,
            req.Year,
            req.Price
        );

        var ok = await _repo.AddAsync(book, ct);
        if (!ok)
            return Conflict("isbn already exists.");

        return CreatedAtAction(nameof(GetByIsbn), new { isbn = book.Isbn }, book);
    }

    [HttpPut("{isbn}")]
    public async Task<ActionResult<Book>> Update(string isbn, [FromBody] UpsertBookRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return BadRequest("isbn is required.");

        var book = new Book(
            isbn,
            req.Title,
            req.Lang,
            req.Authors ?? new(),
            req.Category,
            req.Year,
            req.Price
        );

        var ok = await _repo.UpdateAsync(isbn, book, ct);
        return ok ? Ok(book) : NotFound();
    }

    [HttpDelete("{isbn}")]
    public async Task<IActionResult> Delete(string isbn, CancellationToken ct)
    {
        var ok = await _repo.DeleteAsync(isbn, ct);
        return ok ? NoContent() : NotFound();
    }
}

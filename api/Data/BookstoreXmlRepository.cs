using System.Globalization;
using System.Xml.Linq;
using api.Models;
using Microsoft.Extensions.Options;

namespace api.Data;

public sealed class BookstoreXmlRepository : IBookstoreRepository
{
    private readonly string _path;
    // SemaphoreSlim forms a queue for async access... waits for one to finish before allowing the next...
    // point of this async queue is to avoid save/load collisions that would corrupt the xml file, 
    // while still allowing async cancellations and not blocking threads. basically more api control.
    // also allows for later implementation of an actual db without having to rewrite from sync..
    private readonly SemaphoreSlim _gate = new(1, 1);

    public BookstoreXmlRepository(IOptions<BookstoreXmlOptions> options)
    {
        _path = options.Value.Path;
        if (string.IsNullOrWhiteSpace(_path))
            throw new InvalidOperationException("BookstoreXml:Path is missing.");
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            return LoadUnsafe();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            return LoadUnsafe().FirstOrDefault(b => b.Isbn == isbn);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> AddAsync(Book book, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var books = LoadUnsafe();
            if (books.Any(b => b.Isbn == book.Isbn))
                return false;

            books.Add(book);
            SaveUnsafe(books);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> UpdateAsync(string isbn, Book book, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var books = LoadUnsafe();
            var idx = books.FindIndex(b => b.Isbn == isbn);
            if (idx < 0)
                return false;

            var normalized = book with { Isbn = isbn };
            books[idx] = normalized;
            SaveUnsafe(books);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(string isbn, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var books = LoadUnsafe();
            var removed = books.RemoveAll(b => b.Isbn == isbn) > 0;
            if (!removed)
                return false;

            SaveUnsafe(books);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    private List<Book> LoadUnsafe()
    {
        if (!File.Exists(_path))
            return new List<Book>();

        var doc = XDocument.Load(_path);
        var root = doc.Root;
        if (root is null)
            return new List<Book>();

        return root.Elements("book")
            .Select(ParseBook)
            .Where(b => !string.IsNullOrWhiteSpace(b.Isbn))
            .ToList();
    }

    private static Book ParseBook(XElement b)
    {
        var category = (string?)b.Attribute("category") ?? "";
        var cover = (string?)b.Attribute("cover");

        var isbn = (string?)b.Element("isbn") ?? "";

        var titleEl = b.Element("title");
        var title = (string?)titleEl ?? "";
        var lang = (string?)titleEl?.Attribute("lang") ?? "";

        var authors = b.Elements("author")
            .Select(a => (string?)a ?? "")
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        var year = (int?)b.Element("year") ?? 0;

        var priceText = (string?)b.Element("price") ?? "0";
        _ = decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price);

        return new Book(isbn, title, lang, authors, category, year, price);
    }

    private void SaveUnsafe(List<Book> books)
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(_path))!);

        var doc = new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement("bookstore",
                books.Select(ToXElement)
            )
        );

        var tmp = _path + ".tmp";
        doc.Save(tmp);
        File.Copy(tmp, _path, overwrite: true);
        File.Delete(tmp);
    }

    private static XElement ToXElement(Book b)
    {
        return new XElement("book",
            new XAttribute("category", b.Category),
            new XElement("isbn", b.Isbn),
            new XElement("title",
                string.IsNullOrWhiteSpace(b.Lang) ? null : new XAttribute("lang", b.Lang),
                b.Title
            ),
            b.Authors.Select(a => new XElement("author", a)),
            new XElement("year", b.Year),
            new XElement("price", b.Price.ToString(CultureInfo.InvariantCulture))
        );
    }
}

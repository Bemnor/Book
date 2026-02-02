using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Data
{
    //adding interface as good practice. Helps with testing and future flexibility....
    public interface IBookstoreRepository
    {
        Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default);
        Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default);
        Task<bool> AddAsync(Book book, CancellationToken ct = default);
        Task<bool> UpdateAsync(string isbn, Book book, CancellationToken ct = default);
        Task<bool> DeleteAsync(string isbn, CancellationToken ct = default);
    }
}
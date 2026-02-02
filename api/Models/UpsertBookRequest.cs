using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public sealed record UpsertBookRequest(
        string Isbn,
        string Title,
        string Lang,
        List<string> Authors,
        string Category,
        int Year,
        decimal Price
    )
    {
        
    }
}
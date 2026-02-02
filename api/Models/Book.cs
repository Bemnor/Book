using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    //sealed makes it non-inheritable, record makes it immutable...
    public sealed record Book(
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
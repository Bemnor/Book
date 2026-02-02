using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Data
{
    public class BookstoreXmlOptions
    { //setting class to bind to appsettings.json
        public string Path { get; set; } = string.Empty;
    }
}
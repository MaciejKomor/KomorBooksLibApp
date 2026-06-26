using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksLibApp
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }  
        public string Description { get; set; }
        public BookStatus Status { get; set; }  
        public BookCategory Category { get; set; }
        public string CoverURL { get; set; }
        public int ReleaseYear { get; set; }    
        public string ISBN { get; set; }


        public override string ToString()
        {
            return Title;
        }
    }
}

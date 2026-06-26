using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksLibApp
{
    class BookCategory
    {
        public string Name { get; set; }
        public string Description { get; set; } 

        public ObservableCollection<BookCategory> Subcategories { get; set; } = new ObservableCollection<BookCategory>();

        public BookCategory(string name, string description)
        {
            Name = name;
            Description = description;
            Subcategories = new ObservableCollection<BookCategory>();
        }


    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksLibApp
{
    class BookLibrary
    {
        private static BookLibrary? _instance;
        public static BookLibrary? Instance => _instance ??= new BookLibrary();

        public ObservableCollection<Book> Books { get; set; } = new ObservableCollection<Book>();

        public ObservableCollection<BookCategory> Categories { get; set; } = new ObservableCollection<BookCategory>();

        private BookLibrary()
        {
            // Initialize with some sample data
            var fictionCategory = new BookCategory("Fiction", "Fictional books");
            var nonFictionCategory = new BookCategory("Non-Fiction", "Non-fictional books");
            Categories.Add(fictionCategory);
            Categories.Add(nonFictionCategory);
            Books.Add(new Book
            {
                Title = "Sample Fiction Book",
                Author = "Author A",
                Description = "A sample fiction book.",
                Status = BookStatus.DoPrzeczytania,
                Category = fictionCategory,
                CoverURL = "https://example.com/cover1.jpg",
                ReleaseYear = 2020,
                ISBN = "1234567890"
            });
            Books.Add(new Book
            {
                Title = "Sample Non-Fiction Book",
                Author = "Author B",
                Description = "A sample non-fiction book.",
                Status = BookStatus.WTrakcie,
                Category = nonFictionCategory,
                CoverURL = "https://example.com/cover2.jpg",
                ReleaseYear = 2019,
                ISBN = "0987654321"
            });
        }

    }
}

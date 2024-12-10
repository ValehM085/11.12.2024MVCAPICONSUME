using PB102_Consume.Areas.Admin.ViewModels.Author;
using PB102_Consume.Areas.Admin.ViewModels.Books;
using System.Net.Security;

namespace PB102_Consume.Areas.Admin.ViewModels.BookAuthor
{
    public class BookAuthorVM
    {
        public AuthorVM Author { get; set; }
        public ICollection<BookVM> Books { get; set; }
        public int SelectedBookId { get; set; }
    }
}

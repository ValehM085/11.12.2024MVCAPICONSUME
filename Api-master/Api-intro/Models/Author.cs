using System.ComponentModel.DataAnnotations.Schema;

namespace Api_intro.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Image { get; set; }
        public string Path { get; set; }
        [NotMapped]
        public IFormFile UploadImage { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; }
    }
}

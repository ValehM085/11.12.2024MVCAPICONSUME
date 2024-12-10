using System.ComponentModel.DataAnnotations.Schema;

namespace Api_intro.DTOs.Author
{
    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Image { get; set; }
        public ICollection<string> BookNames { get; set; }
    }
}

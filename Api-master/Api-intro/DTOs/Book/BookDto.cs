namespace Api_intro.DTOs.Book
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PageCount { get; set; }
        public ICollection<string> AuthorNames { get; set; }
    }
}

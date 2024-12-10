namespace PB102_Consume.Areas.Admin.ViewModels.Author
{
    public class AuthorVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Image { get; set; }
        public string Path { get; set; }
        public ICollection<string> BookNames { get; set; }
    }
}

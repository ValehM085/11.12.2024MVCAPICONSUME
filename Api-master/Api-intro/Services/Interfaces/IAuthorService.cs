using Api_intro.DTOs.Author;
using Api_intro.DTOs.Book;

namespace Api_intro.Services.Interfaces
{
    public interface IAuthorService
    {
        Task CreateAsync(AuthorCreateDto author);
        Task<AuthorDto> GetByIdAsync(int id);
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task DeleteAsync(int id);
        Task EditAsync(int id, AuthorEditDto author);
        Task AddBookToAuthor(int authorId, int bookId);
    }
}

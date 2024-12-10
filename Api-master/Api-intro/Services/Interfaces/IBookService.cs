using Api_intro.DTOs.Book;

namespace Api_intro.Services.Interfaces
{
    public interface IBookService
    {
        Task CreateAsync(BookCreateDto book);
        Task<BookDto> GetByIdAsync(int id);
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task DeleteAsync(int id);
        Task EditAsync(int id, BookEditDto book);
    }
}

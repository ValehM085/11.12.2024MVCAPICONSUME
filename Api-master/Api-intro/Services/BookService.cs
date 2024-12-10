using Api_intro.Data;
using Api_intro.DTOs.Book;
using Api_intro.Helpers.Exceptions;
using Api_intro.Models;
using Api_intro.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api_intro.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public BookService(AppDbContext context,
                           IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task CreateAsync(BookCreateDto book)
        {
            await _context.Books.AddAsync(_mapper.Map<Book>(book));
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null)
            {
                throw new NotFoundException("Not Found");
            }
            _context.Remove(book);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, BookEditDto book)
        {
            Book existBook = await _context.Books.AsNoTracking()
                                             .FirstOrDefaultAsync(x => x.Id == id)
                                                ?? throw new NotFoundException("Data not found!");
            _mapper.Map(book, existBook);
            _context.Update(existBook);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _context.Books.AsNoTracking().Include(x => x.BookAuthors).ThenInclude(x=>x.Author).ToListAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto> GetByIdAsync(int id)
        {
            var book = await _context.Books.AsNoTracking().Include(x => x.BookAuthors).FirstOrDefaultAsync(c => c.Id == id);
            if (book is null)
            {
                throw new NotFoundException("Not found");
            }

            return _mapper.Map<BookDto>(book);

        }
    }
}

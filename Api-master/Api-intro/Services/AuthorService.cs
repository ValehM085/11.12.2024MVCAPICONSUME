using Api_intro.Data;
using Api_intro.DTOs.Author;
using Api_intro.Helpers.Exceptions;
using Api_intro.Models;
using Api_intro.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;

namespace Api_intro.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        public AuthorService(AppDbContext context,
                           IMapper mapper,
                           IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;

        }


        public async Task CreateAsync(AuthorCreateDto author)
        {
            var uploadImage = author.UploadImage;
            string fileName = Guid.NewGuid() + "--" + uploadImage.FileName;
            Author newAuthor = new Author
            {
                Name = author.Name,
                Surname = author.Surname,
                Age = author.Age,
                Image = fileName
            };

            if (!Directory.Exists("Images")){
                Directory.CreateDirectory("Images");
            }

            var filePath = Path.Combine(_env.WebRootPath, "Images",fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await author.UploadImage.CopyToAsync(stream);
            }
            await _context.Authors.AddAsync(newAuthor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author is null)
            {
                throw new NotFoundException("Not Found");
            }
            var deletePath = Path.Combine(_env.WebRootPath, "Images", author.Image);
            if (File.Exists(deletePath))
            {
                File.Delete(deletePath);
            }

            _context.Remove(author);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, AuthorEditDto author)
        {
            Author existAuthor = await _context.Authors.AsNoTracking()
                                             .FirstOrDefaultAsync(x => x.Id == id)
                                                ?? throw new NotFoundException("Data not found!");
            string fileName = Guid.NewGuid().ToString() + "--" + author.UploadImage.FileName;

            if (author.UploadImage != null)
            {
                var path = Path.Combine(_env.WebRootPath,"Images",existAuthor.Image);

                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                var createPath = Path.Combine(_env.WebRootPath,"Images",fileName);
                using(FileStream stream = new FileStream(createPath, FileMode.Create))
                {
                    await author.UploadImage.CopyToAsync(stream);
                }
            }
            if (existAuthor.Name is not null)
            {
                existAuthor.Name = author.Name;
            }
            if (existAuthor.Surname is not null)
            {
                existAuthor.Surname = author.Surname;
            }
            if (existAuthor.Age != 0)
            {
                existAuthor.Age = author.Age;
            }
            if (existAuthor.Image is not null)
            {
                existAuthor.Image = fileName;
            }
            _context.Update(existAuthor);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _context.Authors.AsNoTracking().Include(x => x.BookAuthors).ThenInclude(x=>x.Book).ToListAsync();
            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }

        public async Task<AuthorDto> GetByIdAsync(int id)
        {
            var author = await _context.Authors.AsNoTracking().Include(x => x.BookAuthors).ThenInclude(x=>x.Book).FirstOrDefaultAsync(c => c.Id == id);
            if (author is null)
            {
                throw new NotFoundException("Not found");
            }

            return _mapper.Map<AuthorDto>(author);
        }
        public async Task AddBookToAuthor(int authorId,int bookId)
        {
            await _context.BookAuthors.AddAsync(new BookAuthor
            {
                AuthorId = authorId,
                BookId = bookId
            });
            await _context.SaveChangesAsync();
        }
    }
}

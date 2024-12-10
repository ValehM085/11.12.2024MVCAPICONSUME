using Api_intro.DTOs.Author;
using Api_intro.DTOs.Book;
using Api_intro.Helpers.Exceptions;
using Api_intro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api_intro.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] AuthorCreateDto request)
        {
            await _authorService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Successfully created");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var author = await _authorService.GetByIdAsync(id);
                return Ok(author);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }


        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _authorService.GetAllAsync();
            return Ok(authors);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            await _authorService.DeleteAsync(id);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromBody] AuthorEditDto request)
        {
            try
            {
                await _authorService.EditAsync(id, request);
                return Ok();
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }
        [HttpGet("{authorId}/{bookId}")]
        public async Task<IActionResult> AddBookToAuthor([FromRoute] int authorId, [FromRoute] int bookId)
        {
            await _authorService.AddBookToAuthor(authorId, bookId);
            return Ok();
        }
    }
}

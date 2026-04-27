using LibraryApplication.DTOs;
using LibraryApplication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library_DDD_model_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound("Cannot find Book.");
            return Ok(book);
        }

        [HttpPost]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> Create([FromBody] CreateBookRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _bookService.CreateBookAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookRequest request)
        {
            await _bookService.UpdateBookAsync(id, request);
            return Ok("Update Book Successfully.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _bookService.DeleteBookAsync(id);
            return Ok("Delete Book Successfully.");
        }

        [HttpPut("restore/{id}")]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> RestoreBook(Guid id)
        {
            await _bookService.RestoreBookAsync(id);
            return Ok("Restored Book Successfully.");
        }
    }
}
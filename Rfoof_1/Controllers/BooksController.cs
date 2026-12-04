using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rfoof_1.Dtos.Book;
using Rfoof_1.Filters;
using Rfoof_1.Helpers;
using Rfoof_1.Interfaces;
using Rfoof_1.Mappers;

namespace Rfoof_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepo;

        public BooksController(IBookRepository bookRepo)
        {
            _bookRepo = bookRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var books = await _bookRepo.GetAllAsync(query);
            var booksDto = books.Select(b => b.ToBookDto()).ToList();
            return Ok(booksDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var book = await _bookRepo.GetByIdAsync(id);
            if (book == null) return NotFound();

            return Ok(book.ToBookDto());
        }

        [HttpPost]
        [Authorize]
        [ServiceFilter(typeof(ValidatorFilter<BookRequestDto>))]
        public async Task<IActionResult> Create([FromBody] BookRequestDto bookDto)
        {
            var bookModel = bookDto.ToBookFromCreateDto();
            await _bookRepo.CreateAsync(bookModel);

            return CreatedAtAction(nameof(GetById), new { id = bookModel.Id }, bookModel.ToBookDto());
        }

        [HttpPut("{id}")]
        [Authorize]
        [ServiceFilter(typeof(ValidatorFilter<BookRequestDto>))]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] BookRequestDto updateDto)
        {
            var bookModel = await _bookRepo.UpdateAsync(id, updateDto.ToBookFromCreateDto());
            if (bookModel == null) return NotFound();

            return Ok(bookModel.ToBookDto());
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var bookModel = await _bookRepo.DeleteAsync(id);
            if (bookModel == null) return NotFound();

            return NoContent();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Rfoof_1.Dtos;
using Rfoof_1.Interfaces;
using Rfoof_1.Mappers;

namespace Rfoof_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepo;

        public AuthorsController(IAuthorRepository authorRepo)
        {
            _authorRepo = authorRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _authorRepo.GetAllAsync();
            // بنستخدم دالة التحويل اللي في AuthorMappers.cs
            var authorsDto = authors.Select(a => a.ToAuthorDto()).ToList();
            return Ok(authorsDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var author = await _authorRepo.GetByIdAsync(id);
            if (author == null) return NotFound();

            return Ok(author.ToAuthorDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorDto authorDto)
        {
            var authorModel = authorDto.ToAuthorFromCreateDto(); // أو اسم دالة التحويل في AuthorMappers عندك
            await _authorRepo.CreateAsync(authorModel);

            return CreatedAtAction(nameof(GetById), new { id = authorModel.Id }, authorModel.ToAuthorDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] AuthorDto updateDto)
        {
            var authorModel = await _authorRepo.UpdateAsync(id, updateDto.ToAuthorFromCreateDto());
            if (authorModel == null) return NotFound();

            return Ok(authorModel.ToAuthorDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var authorModel = await _authorRepo.DeleteAsync(id);
            if (authorModel == null) return NotFound();

            return NoContent();
        }
    }
}

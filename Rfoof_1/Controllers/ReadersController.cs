using Microsoft.AspNetCore.Mvc;
using Rfoof_1.Dtos;
using Rfoof_1.Interfaces;
using Rfoof_1.Mappers;

namespace Rfoof_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReadersController : ControllerBase
    {
        private readonly IReaderRepository _readerRepo;

        public ReadersController(IReaderRepository readerRepo)
        {
            _readerRepo = readerRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var readers = await _readerRepo.GetAllAsync();
            var readersDto = readers.Select(r => r.ToReaderDto()).ToList();
            return Ok(readersDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var reader = await _readerRepo.GetByIdAsync(id);
            if (reader == null) return NotFound();

            return Ok(reader.ToReaderDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReaderDto readerDto)
        {
            var readerModel = readerDto.ToReaderFromCreateDto();
            await _readerRepo.CreateAsync(readerModel);

            return CreatedAtAction(nameof(GetById), new { id = readerModel.Id }, readerModel.ToReaderDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ReaderDto updateDto)
        {
            var readerModel = await _readerRepo.UpdateAsync(id, updateDto.ToReaderFromCreateDto());
            if (readerModel == null) return NotFound();

            return Ok(readerModel.ToReaderDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var readerModel = await _readerRepo.DeleteAsync(id);
            if (readerModel == null) return NotFound();

            return NoContent();
        }
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rfoof_1.Data;
using Rfoof_1.Models;
using Rfoof_1.Models.Mappers;
using System.Collections;
using Rfoof_1.Models.Dtos;
using Rfoof_1.Models.Mappers;

namespace Rfoof_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly WebDBContext _context;

        public BooksController(WebDBContext context)
        {
            _context = context;// by ref --> to edit by one way
        }

       
        [HttpGet("GetAllBooks")]
        public async Task<IActionResult> GetAllBooks()
        {



            //var Books = await _context.Books
            //    .Select(b => BookMappers.toDto(b))
            //    .ToListAsync();







            List<Book> books = await _context.Books.ToListAsync();
            List<BookDto> bookDTOs = new List<BookDto>();
            foreach (var book in books)
            {
                bookDTOs.Add(BookMappers.toDto(book));
            }

            return Ok(bookDTOs);
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            //Book book = _context.Books.FirstOrDefault(b => b.Id == id);
            Book book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> addNewbook(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync ();
            return Ok(book);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> updateBook(int id, Book newBook)
        {
            Book oldBook = _context.Books.Find(id);
            if (oldBook == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }
            //oldBook.Title = newBook.Title;
            //oldBook.price = newBook.price;
            //oldBook.AuthorId = newBook.AuthorId;
            //oldBook.CategoryId = newBook.CategoryId;
            //_context.SaveChanges();
            _context.Books.Update(newBook);
            await _context.SaveChangesAsync();
            return Ok(newBook);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStockById(int id)
        {
            //Hard Delete 
            //Stock stock = _context.Stocks.Find(id);
            //_context.Stocks.Remove(stock);
            //_context.SaveChanges();

            //Soft Delete
            Book book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return BadRequest($"Not Found Book With Id = {id}");//404
            };
            await _context.SaveChangesAsync();
            return Ok(book);
        }

    }
}

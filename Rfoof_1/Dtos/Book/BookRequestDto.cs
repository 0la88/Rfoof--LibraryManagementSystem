using System.ComponentModel.DataAnnotations;
namespace Rfoof_1.Dtos.Book
{
    public class BookRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }
}

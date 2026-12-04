using System.ComponentModel.DataAnnotations;

namespace Rfoof_MVC.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }

    public class BookRequestViewModel
    {
        [Required(ErrorMessage = "عنوان الكتاب مطلوب")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int AuthorId { get; set; } = 1;
        public int CategoryId { get; set; } = 1;
    }
}
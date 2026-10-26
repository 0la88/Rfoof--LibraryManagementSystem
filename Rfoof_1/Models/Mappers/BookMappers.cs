using Rfoof_1.Models.Dtos;
namespace Rfoof_1.Models.Mappers
{
    public static class BookMappers
    {
        public static BookDto toDto(Book book)
        {
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Price = book.price
            };
        }
    }
}

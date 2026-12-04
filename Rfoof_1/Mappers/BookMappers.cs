using Rfoof_1.Dtos.Book;
using Rfoof_1.Models;

namespace Rfoof_1.Mappers
{
    public static class BookMappers
    {
        public static BookDto ToBookDto(this Book bookModel)
        {
            return new BookDto
            {
                Id = bookModel.Id,
                Title = bookModel.Title,
                Price = bookModel.Price,
            };
        }

        public static Book ToBookFromCreateDto(this BookRequestDto bookDto)
        {
            return new Book
            {
                Title = bookDto.Title,
                Price = bookDto.Price,
                AuthorId = bookDto.AuthorId,
                CategoryId = bookDto.CategoryId
            };
        }
    }
}

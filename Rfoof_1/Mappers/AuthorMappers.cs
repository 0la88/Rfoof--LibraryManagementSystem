using Rfoof_1.Dtos;
using Rfoof_1.Models;

namespace Rfoof_1.Mappers
{
    public static class AuthorMappers
    {
        public static AuthorDto ToAuthorDto(this Author authorModel)
        {
            return new AuthorDto
            {
                Id = authorModel.Id,
                Name = authorModel.Name
            };
        }

        public static Author ToAuthorFromCreateDto(this AuthorDto authorDto)
        {
            return new Author
            {
                Name = authorDto.Name
            };
        }
    }
}

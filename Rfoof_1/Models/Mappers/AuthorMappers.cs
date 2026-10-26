using Rfoof_1.Models.Dtos;

namespace Rfoof_1.Models.Mappers
{
    public class AuthorMappers
    {
        public static class AuthorMapper
        {
            public static AuthorDto ToDto(Author author)
            {
                return new AuthorDto
                {
                    Id = author.Id,
                    Name = author.Name
                };
            }
        }
    }
}

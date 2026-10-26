using Rfoof_1.Models.Dtos;

namespace Rfoof_1.Models.Mappers
{

        public static class ReaderMapper
        {
            public static ReaderDto ToDto(Reader reader)
            {
                return new ReaderDto
                {
                    Id = reader.Id,
                    Name = reader.Name
                };
            }
        }
    }
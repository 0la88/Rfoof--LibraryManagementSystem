using Rfoof_1.Dtos;
using Rfoof_1.Models;

namespace Rfoof_1.Mappers
{
    public static class ReaderMapper
    {
        public static ReaderDto ToReaderDto(this Reader readerModel)
        {
            return new ReaderDto
            {
                Id = readerModel.Id,
                Name = readerModel.Name
            };
        }

        public static Reader ToReaderFromCreateDto(this ReaderDto readerDto)
        {
            return new Reader
            {
                Name = readerDto.Name
            };
        }
    }
}
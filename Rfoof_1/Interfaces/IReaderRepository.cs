using Rfoof_1.Models;

namespace Rfoof_1.Interfaces
{
    public interface IReaderRepository
    {
        Task<List<Reader>> GetAllAsync();
        Task<Reader?> GetByIdAsync(int id);
        Task<Reader> CreateAsync(Reader readerModel);
        Task<Reader?> UpdateAsync(int id, Reader readerModel);
        Task<Reader?> DeleteAsync(int id);
    }
}

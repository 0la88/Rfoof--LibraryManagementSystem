using Rfoof_1.Models;

namespace Rfoof_1.Interfaces
{
    public interface IAuthorRepository
    {
        Task<List<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
        Task<Author> CreateAsync(Author authorModel);
        Task<Author?> UpdateAsync(int id, Author authorModel);
        Task<Author?> DeleteAsync(int id);
    }
}
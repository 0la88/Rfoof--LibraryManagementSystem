using Rfoof_1.Models;

namespace Rfoof_1.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category categoryModel);
        Task<Category?> UpdateAsync(int id, Category categoryModel);
        Task<Category?> DeleteAsync(int id);
    }
}
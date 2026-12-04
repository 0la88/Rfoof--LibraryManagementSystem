using Microsoft.EntityFrameworkCore;
using Rfoof_1.Data;
using Rfoof_1.Interfaces;
using Rfoof_1.Models;

namespace Rfoof_1.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly WebDBContext _context;

        public CategoryRepository(WebDBContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category> CreateAsync(Category categoryModel)
        {
            await _context.Categories.AddAsync(categoryModel);
            await _context.SaveChangesAsync();
            return categoryModel;
        }

        public async Task<Category?> UpdateAsync(int id, Category categoryModel)
        {
            var existingCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCategory == null) return null;

           
            existingCategory.Name = categoryModel.Name;

            await _context.SaveChangesAsync();
            return existingCategory;
        }

        public async Task<Category?> DeleteAsync(int id)
        {
            var categoryModel = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (categoryModel == null) return null;

            _context.Categories.Remove(categoryModel);
            await _context.SaveChangesAsync();
            return categoryModel;
        }
    }
}
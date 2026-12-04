using Microsoft.EntityFrameworkCore;
using Rfoof_1.Data;
using Rfoof_1.Interfaces;
using Rfoof_1.Models;

namespace Rfoof_1.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly WebDBContext _context;

        public AuthorRepository(WebDBContext context)
        {
            _context = context;
        }

        public async Task<List<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Author> CreateAsync(Author authorModel)
        {
            await _context.Authors.AddAsync(authorModel);
            await _context.SaveChangesAsync();
            return authorModel;
        }

        public async Task<Author?> UpdateAsync(int id, Author authorModel)
        {
            var existingAuthor = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
            if (existingAuthor == null) return null;

         
            existingAuthor.Name = authorModel.Name;

            await _context.SaveChangesAsync();
            return existingAuthor;
        }

        public async Task<Author?> DeleteAsync(int id)
        {
            var authorModel = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
            if (authorModel == null) return null;

            _context.Authors.Remove(authorModel);
            await _context.SaveChangesAsync();
            return authorModel;
        }
    }
}

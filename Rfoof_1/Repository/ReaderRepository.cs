using Microsoft.EntityFrameworkCore;
using Rfoof_1.Data;
using Rfoof_1.Interfaces;
using Rfoof_1.Models;

namespace Rfoof_1.Repository
{
    public class ReaderRepository : IReaderRepository
    {
        private readonly WebDBContext _context;

        public ReaderRepository(WebDBContext context)
        {
            _context = context;
        }

        public async Task<List<Reader>> GetAllAsync()
        {
            return await _context.Readers.ToListAsync();
        }

        public async Task<Reader?> GetByIdAsync(int id)
        {
            return await _context.Readers.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Reader> CreateAsync(Reader readerModel)
        {
            await _context.Readers.AddAsync(readerModel);
            await _context.SaveChangesAsync();
            return readerModel;
        }

        public async Task<Reader?> UpdateAsync(int id, Reader readerModel)
        {
            var existingReader = await _context.Readers.FirstOrDefaultAsync(r => r.Id == id);
            if (existingReader == null) return null;

            // عدّلي أو زودي الخصائص هنا حسب الموجودة جوه Reader.cs (زي Email أو Phone)
            existingReader.Name = readerModel.Name;

            await _context.SaveChangesAsync();
            return existingReader;
        }

        public async Task<Reader?> DeleteAsync(int id)
        {
            var readerModel = await _context.Readers.FirstOrDefaultAsync(r => r.Id == id);
            if (readerModel == null) return null;

            _context.Readers.Remove(readerModel);
            await _context.SaveChangesAsync();
            return readerModel;
        }
    }
}
using Rfoof_1.Helpers;
using Rfoof_1.Models;

namespace Rfoof_1.Interfaces
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync(QueryObject query);
        Task<Book?> GetByIdAsync(int id);
        Task<Book> CreateAsync(Book bookModel);
        Task<Book?> UpdateAsync(int id, Book bookModel);
        Task<Book?> DeleteAsync(int id);
    }
}
using Microsoft.EntityFrameworkCore;
using Rfoof_1.Data;
using Rfoof_1.Helpers; // ← 1. التعديل الأول: إضافة السطر ده
using Rfoof_1.Interfaces;
using Rfoof_1.Models;

namespace Rfoof_1.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly WebDBContext _context;

        public BookRepository(WebDBContext context)
        {
            _context = context;
        }

        // 2. التعديل الثاني: جلب الكتب مع البحث والترتيب وتقسيم الصفحات
        public async Task<List<Book>> GetAllAsync(QueryObject query)
        {
            var books = _context.Books.AsQueryable();

            // البحث والفلترة
            if (!string.IsNullOrWhiteSpace(query.Title))
            {
                books = books.Where(b => b.Title.Contains(query.Title));
            }

            if (query.AuthorId.HasValue)
            {
                books = books.Where(b => b.AuthorId == query.AuthorId.Value);
            }

            if (query.CategoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == query.CategoryId.Value);
            }

            // الترتيب
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDescending ? books.OrderByDescending(b => b.Title) : books.OrderBy(b => b.Title);
                }
                else if (query.SortBy.Equals("Price", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDescending ? books.OrderByDescending(b => b.Price) : books.OrderBy(b => b.Price);
                }
            }

            // تقسيم الصفحات (Pagination)
            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await books.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        // جلب كتاب برقم الـ ID
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        }

        // إضافة كتاب جديد
        public async Task<Book> CreateAsync(Book bookModel)
        {
            await _context.Books.AddAsync(bookModel);
            await _context.SaveChangesAsync();
            return bookModel;
        }

        // تعديل بيانات كتاب
        public async Task<Book?> UpdateAsync(int id, Book bookModel)
        {
            var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (existingBook == null)
            {
                return null;
            }

            existingBook.Title = bookModel.Title;
            existingBook.Price = bookModel.Price;
            existingBook.AuthorId = bookModel.AuthorId;
            existingBook.CategoryId = bookModel.CategoryId;

            await _context.SaveChangesAsync();
            return existingBook;
        }

        // حذف كتاب
        public async Task<Book?> DeleteAsync(int id)
        {
            var bookModel = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (bookModel == null)
            {
                return null;
            }

            _context.Books.Remove(bookModel);
            await _context.SaveChangesAsync();
            return bookModel;
        }
    }
}
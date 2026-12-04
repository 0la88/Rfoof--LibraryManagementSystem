using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rfoof_1.Models;

namespace Rfoof_1.Data
{
    public class WebDBContext : IdentityDbContext<AppUser>
    {
        public WebDBContext(DbContextOptions<WebDBContext> options) : base(options) { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Reader> Readers { get; set; }

        protected override void OnModelCreating(ModelBuilder Builder)
        {
            base.OnModelCreating(Builder);

            // 1. إضافة الصلاحيات (Admin و User) مع تثبيت ConcurrencyStamp
            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = "1",
                    ConcurrencyStamp = "1",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = "2",
                    ConcurrencyStamp = "2",
                    Name = "User",
                    NormalizedName = "USER"
                }
            };
            Builder.Entity<IdentityRole>().HasData(roles);

            // 2. البيانات الأساسية بتاعتك زي ما هي
            Builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Classics", Description = "Classic Literature", IsActive = true },
                new Category { Id = 2, Name = "Novels", Description = "Fictional Novels", IsActive = true }
            );

            Builder.Entity<Author>().HasData(
                new Author
                { Id = 1, Name = "F. Scott Fitzgerald", Nationality = "American", DateOfBirth = "1896" },
                new Author
                { Id = 2, Name = "Harper Lee", Nationality = "American", DateOfBirth = "1926" }
            );

            Builder.Entity<Reader>().HasData(
                new Reader
                { Id = 1, Name = "Ali", Email = "ali@test.com", Phone = "0100000000" },
                new Reader
                { Id = 2, Name = "Mona", Email = "mona@test.com", Phone = "0110000000" }
            );

            Builder.Entity<Book>().HasData(
                new Book()
                {
                    Id = 1,
                    Title = "The Great Gatsby",
                    Price = 10.99m,
                    AuthorId = 1,
                    CategoryId = 1,
                    ReaderId = 1
                },
                new Book()
                {
                    Id = 2,
                    Title = "To Kill a Mockingbird",
                    Price = 12.99m,
                    AuthorId = 2,
                    CategoryId = 2,
                    ReaderId = 2
                }
            );
        }
    }
}
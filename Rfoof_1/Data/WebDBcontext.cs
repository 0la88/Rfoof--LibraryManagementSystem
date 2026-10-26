using Microsoft.EntityFrameworkCore;
using Rfoof_1.Models;
using System.Reflection.Emit;

namespace Rfoof_1.Data
{
    public class WebDBContext : DbContext
    {
        public WebDBContext(DbContextOptions<WebDBContext> options) : base(options){ }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Reader> Readers { get; set; }

        protected override void OnModelCreating(ModelBuilder Builder)
        {
            base.OnModelCreating(Builder);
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
                new Reader { 
                    Id = 1, Name = "Ali", Email = "ali@test.com", Phone = "0100000000" },
                new Reader 
                { Id = 2, Name = "Mona", Email = "mona@test.com", Phone = "0110000000" }
            );

            Builder.Entity<Book>().HasData(

               
                new Book()
                {
                    Id = 1, 
                    Title = "The Great Gatsby",
                    price = 10.99m,
                    AuthorId = 1,
                    CategoryId = 1,
                    ReaderId = 1
                },
                new Book()
                {
                    Id = 2,
                    Title = "To Kill a Mockingbird",
                    price = 12.99m,
                    AuthorId = 2,
                    CategoryId = 2,
                    ReaderId = 2
                }
                );
        }

    }
}

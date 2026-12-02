using Microsoft.EntityFrameworkCore;
using ReadMoreBooks.DbContexts;

namespace ReadMoreBooks;

internal class Program
{
    static void Main(string[] args)
    {
        ReadMoreBooksDbContext dbContext = new ReadMoreBooksDbContext();
        dbContext.Database.Migrate();

        Console.WriteLine("ReadMoreBooksDb is ready.");

        dbContext.Books.Where(b => b.IsInStock).ToList()
            .ForEach(b => Console.WriteLine($"BookId: {b.BookId}, Title: {b.Title}, Price: {b.Price}"));

        dbContext.Authors.ToList()
            .ForEach(a => Console.WriteLine($"Id: {a.Id}, Name: {a.FullName}, Email: {a.Email}"));

        dbContext.Categories.Where(c => c.IsActive).ToList()
            .ForEach(c => Console.WriteLine($"Id: {c.Id}, Name: {c.Name}, IsActive: {c.IsActive}"));
    }
}

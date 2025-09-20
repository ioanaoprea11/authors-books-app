using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.DTOs;
using Xunit;

namespace AuthorsBooksApp.Tests
{
    public class BookServiceTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateBookAsync_ShouldCreateBookSuccessfully()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var logService = new LogService(context);
            var authorService = new AuthorService(context, null, logService);
            var bookService = new BookService(context, null, authorService); // CloudinaryService is null for testing
            
            // First create a genre
            var genre = new Genre { Code = "FIC", Name = "Fiction" };
            context.Genres.Add(genre);
            await context.SaveChangesAsync();

            var createBookDto = new CreateBookDTO
            {
                Title = "Test Book",
                ISBN = "978-0-123456-78-9",
                Genre = "FIC",
                IsAdapted = false,
                Description = "A test book for unit testing",
                MainAuthor = new AuthorInputDTO
                {
                    FirstName = "Test",
                    LastName = "Author",
                    Nationality = "American"
                }
            };

            // Act
            var result = await bookService.CreateBookAsync(createBookDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Book", result.Title);
            Assert.Equal("978-0-123456-78-9", result.ISBN);
            Assert.Equal("Fiction", result.Genre);

            // Verify book was saved to database
            var savedBook = await context.Books.FirstOrDefaultAsync(b => b.ISBN == "978-0-123456-78-9");
            Assert.NotNull(savedBook);
            Assert.Equal("Test Book", savedBook.Title);
            Assert.Equal("978-0-123456-78-9", savedBook.ISBN);
        }

        [Fact]
        public async Task GetAllBooksAsync_ShouldReturnAllBooks()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var logService = new LogService(context);
            var authorService = new AuthorService(context, null, logService);
            var bookService = new BookService(context, null, authorService);
            
            // Add test books to database
            var books = new List<Book>
            {
                new Book { ISBN = "978-0-111111-11-1", Title = "Book 1", Genre = "FIC" },
                new Book { ISBN = "978-0-222222-22-2", Title = "Book 2", Genre = "NON" },
                new Book { ISBN = "978-0-333333-33-3", Title = "Book 3", Genre = "SCI" }
            };
            
            context.Books.AddRange(books);
            await context.SaveChangesAsync();

            // Act
            var result = await bookService.GetAllBooksAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            Assert.Contains(result, b => b.Title == "Book 1");
            Assert.Contains(result, b => b.Title == "Book 2");
            Assert.Contains(result, b => b.Title == "Book 3");
        }
    }
}

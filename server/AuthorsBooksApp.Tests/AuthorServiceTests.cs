using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.DTOs;
using Xunit;

namespace AuthorsBooksApp.Tests
{
    public class AuthorServiceTests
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
        public async Task CreateAuthorAsync_ShouldCreateAuthorSuccessfully()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var logService = new LogService(context);
            var authorService = new AuthorService(context, null, logService); // CloudinaryService is null for testing
            
            var createAuthorDto = new CreateAuthorDTO
            {
                FirstName = "William",
                LastName = "Shakespeare",
                Nationality = "British"
            };

            // Act
            var result = await authorService.CreateAuthorAsync(createAuthorDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("William", result.FirstName);
            Assert.Equal("Shakespeare", result.LastName);
            Assert.Equal("British", result.Nationality);

            // Verify author was saved to database
            var savedAuthor = await context.Authors.FirstOrDefaultAsync(a => a.FirstName == "William" && a.LastName == "Shakespeare");
            Assert.NotNull(savedAuthor);
            Assert.Equal("William", savedAuthor.FirstName);
            Assert.Equal("Shakespeare", savedAuthor.LastName);
        }

        [Fact]
        public async Task GetAllAuthorsAsync_ShouldReturnAllAuthors()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var logService = new LogService(context);
            var authorService = new AuthorService(context, null, logService);
            
            // Add test authors to database
            var authors = new List<Author>
            {
                new Author { FirstName = "Author1", LastName = "Test1", Nationality = "American" },
                new Author { FirstName = "Author2", LastName = "Test2", Nationality = "British" },
                new Author { FirstName = "Author3", LastName = "Test3", Nationality = "French" }
            };
            
            context.Authors.AddRange(authors);
            await context.SaveChangesAsync();

            // Act
            var result = await authorService.GetAllAuthorsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            Assert.Contains(result, a => a.FirstName == "Author1");
            Assert.Contains(result, a => a.FirstName == "Author2");
            Assert.Contains(result, a => a.FirstName == "Author3");
        }
    }
}

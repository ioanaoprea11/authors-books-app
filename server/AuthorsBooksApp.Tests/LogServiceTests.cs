using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.Services;
using Xunit;

namespace AuthorsBooksApp.Tests
{
    public class LogServiceTests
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
        public async Task LogActionAsync_ShouldWriteToDatabase()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var logService = new LogService(context);
            
            // Create a test user first
            var user = new User
            {
                UserId = 1,
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                Role = UserRole.Basic
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            await logService.LogActionAsync(1, "TEST_ACTION", "Test log entry");

            // Assert
            var logEntry = await context.Logs.FirstOrDefaultAsync(l => l.UserId == 1);
            Assert.NotNull(logEntry);
            Assert.Equal("TEST_ACTION", logEntry.Action);
            Assert.Equal("Test log entry", logEntry.Details);
            Assert.Equal(1, logEntry.UserId);
            Assert.True(logEntry.Timestamp > DateTime.UtcNow.AddMinutes(-1));
        }

        [Fact]
        public async Task GetLogsAsync_ShouldReturnPaginatedResults()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var logService = new LogService(context);
            
            // Create a test user
            var user = new User
            {
                UserId = 1,
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                Role = UserRole.Basic
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Create multiple log entries
            for (int i = 1; i <= 5; i++)
            {
                context.Logs.Add(new Log
                {
                    UserId = 1,
                    Action = $"ACTION_{i}",
                    Details = $"Test log {i}",
                    Timestamp = DateTime.UtcNow.AddMinutes(-i)
                });
            }
            await context.SaveChangesAsync();

            // Act
            var result = await logService.GetLogsAsync(1, 3, null, null, null, null);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Logs.Count);
            Assert.Equal(5, result.TotalLogs);
            Assert.Equal(2, result.TotalPages);
        }
    }
}

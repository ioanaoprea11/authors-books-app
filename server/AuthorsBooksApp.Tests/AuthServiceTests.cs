using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AuthorsBooksApp.Tests
{
    public class AuthServiceTests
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
        public async Task RegisterUser_ShouldCreateUserSuccessfully()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    {"Jwt:Key", "ThisIsAVeryLongSecretKeyForJWTTokenGeneration123456789"},
                    {"Jwt:Issuer", "AuthorsBooksApp"},
                    {"Jwt:Audience", "AuthorsBooksAppUsers"}
                })
                .Build();
            var authService = new AuthService(context, configuration);
            var registerDto = new AuthorsBooksApp.API.DTOs.RegisterDTO
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Password = "password123",
                Role = "Basic"
            };

            // Act
            var result = await authService.RegisterAsync(registerDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("john.doe@example.com", result.Email);
            Assert.NotNull(result.Token);

            // Verify user was saved to database
            var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Email == "john.doe@example.com");
            Assert.NotNull(savedUser);
            Assert.Equal("John", savedUser.FirstName);
            Assert.Equal("Doe", savedUser.LastName);
            Assert.Equal("john.doe@example.com", savedUser.Email);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnToken()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    {"Jwt:Key", "ThisIsAVeryLongSecretKeyForJWTTokenGeneration123456789"},
                    {"Jwt:Issuer", "AuthorsBooksApp"},
                    {"Jwt:Audience", "AuthorsBooksAppUsers"}
                })
                .Build();
            var authService = new AuthService(context, configuration);
            
            // First register a user
            var registerDto = new AuthorsBooksApp.API.DTOs.RegisterDTO
            {
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Password = "password123",
                Role = "Basic"
            };
            await authService.RegisterAsync(registerDto);

            var loginDto = new AuthorsBooksApp.API.DTOs.LoginDTO
            {
                Email = "jane.smith@example.com",
                Password = "password123"
            };

            // Act
            var result = await authService.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("jane.smith@example.com", result.Email);
            Assert.NotNull(result.Token);
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ShouldThrowException()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    {"Jwt:Key", "ThisIsAVeryLongSecretKeyForJWTTokenGeneration123456789"},
                    {"Jwt:Issuer", "AuthorsBooksApp"},
                    {"Jwt:Audience", "AuthorsBooksAppUsers"}
                })
                .Build();
            var authService = new AuthService(context, configuration);
            
            var loginDto = new AuthorsBooksApp.API.DTOs.LoginDTO
            {
                Email = "nonexistent@example.com",
                Password = "wrongpassword"
            };

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => authService.LoginAsync(loginDto));
        }
    }
}

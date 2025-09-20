using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.DTOs;
using Xunit;

namespace AuthorsBooksApp.Tests
{
    public class UserServiceTests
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
        public async Task UpdateUserProfileAsync_ShouldUpdateUserSuccessfully()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var userService = new UserService(context, null); // CloudinaryService is null for testing
            
            // Create a test user
            var user = new User
            {
                UserId = 1,
                FirstName = "Original",
                LastName = "Name",
                Email = "original@example.com",
                PasswordHash = "hashedpassword",
                Role = UserRole.Basic
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var updateDto = new UpdateUserProfileDTO
            {
                FirstName = "Updated",
                LastName = "Name",
                Email = "updated@example.com"
            };

            // Act
            var result = await userService.UpdateUserProfileAsync(1, updateDto);

            // Assert
            Assert.True(result);
            
            // Verify user was updated in database
            var updatedUser = await context.Users.FirstOrDefaultAsync(u => u.UserId == 1);
            Assert.NotNull(updatedUser);
            Assert.Equal("Updated", updatedUser.FirstName);
            Assert.Equal("updated@example.com", updatedUser.Email);
        }

        [Fact]
        public async Task ChangePasswordAsync_WithValidOldPassword_ShouldChangePassword()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var userService = new UserService(context, null);
            
            // Create a test user with known password hash
            var user = new User
            {
                UserId = 1,
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("oldpassword"),
                Role = UserRole.Basic
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var changePasswordDto = new ChangePasswordDTO
            {
                OldPassword = "oldpassword",
                NewPassword = "newpassword123"
            };

            // Act
            var result = await userService.ChangePasswordAsync(1, changePasswordDto);

            // Assert
            Assert.True(result);
            
            // Verify password was changed in database
            var updatedUser = await context.Users.FirstOrDefaultAsync(u => u.UserId == 1);
            Assert.NotNull(updatedUser);
            Assert.True(BCrypt.Net.BCrypt.Verify("newpassword123", updatedUser.PasswordHash));
        }
    }
}

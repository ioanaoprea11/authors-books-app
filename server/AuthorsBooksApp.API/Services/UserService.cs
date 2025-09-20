using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;

        public UserService(AppDbContext context, ICloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<UserProfileDTO> GetUserProfileAsync(int userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                throw new InvalidOperationException("User not found");

            return new UserProfileDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ProfileImage = user.ProfileImage,
                Role = user.Role.ToString()
            };
        }

        public async Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileDTO updateDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return false;

            Console.WriteLine($"Updating user {userId}:");
            Console.WriteLine($"Old email: {user.Email}");
            Console.WriteLine($"New email: {updateDto.Email}");
            Console.WriteLine($"Old firstName: {user.FirstName}");
            Console.WriteLine($"New firstName: {updateDto.FirstName}");
            Console.WriteLine($"Old lastName: {user.LastName}");
            Console.WriteLine($"New lastName: {updateDto.LastName}");

            // Update basic info
            user.FirstName = updateDto.FirstName;
            user.LastName = updateDto.LastName;
            user.Email = updateDto.Email;

            // Handle profile image
            if (updateDto.ProfileImage != null)
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(user.ProfileImage))
                {
                    var oldPublicId = _cloudinaryService.ExtractPublicIdFromUrl(user.ProfileImage);
                    Console.WriteLine($"Deleting old user profile image with public ID: {oldPublicId}");
                    await _cloudinaryService.DeleteImageAsync(oldPublicId);
                }

                // Upload new image
                var imageUrl = await _cloudinaryService.UploadImageAsync(updateDto.ProfileImage);
                user.ProfileImage = imageUrl;
            }

            await _context.SaveChangesAsync();
            
            Console.WriteLine($"After SaveChanges:");
            Console.WriteLine($"User email: {user.Email}");
            Console.WriteLine($"User firstName: {user.FirstName}");
            Console.WriteLine($"User lastName: {user.LastName}");
            
            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDTO changePasswordDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return false;

            // Verify old password
            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.OldPassword, user.PasswordHash))
                return false;

            // Hash new password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteUserAsync(User user)
        {
            try
            {
                Console.WriteLine($"Attempting to delete user: {user.FirstName} {user.LastName} (ID: {user.UserId})");

                // Delete profile image if exists
                if (!string.IsNullOrEmpty(user.ProfileImage))
                {
                    try
                    {
                        var publicId = _cloudinaryService.ExtractPublicIdFromUrl(user.ProfileImage);
                        Console.WriteLine($"Deleting user profile image with public ID: {publicId}");
                        await _cloudinaryService.DeleteImageAsync(publicId);
                        Console.WriteLine("Profile image deleted successfully");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Warning: Failed to delete profile image: {ex.Message}");
                        // Continue with user deletion even if image deletion fails
                    }
                }

                Console.WriteLine("Removing user from context...");
                _context.Users.Remove(user);
                
                Console.WriteLine("Saving changes to database...");
                await _context.SaveChangesAsync();
                
                Console.WriteLine("User deleted successfully (logs preserved with null UserId)");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<List<UserProfileDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Select(u => new UserProfileDTO
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    ProfileImage = u.ProfileImage,
                    Role = u.Role.ToString()
                })
                .ToListAsync();

            return users;
        }
    }
}

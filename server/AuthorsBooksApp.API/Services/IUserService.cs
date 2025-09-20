using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Models;

namespace AuthorsBooksApp.API.Services
{
    public interface IUserService
    {
        Task<UserProfileDTO> GetUserProfileAsync(int userId);
        Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileDTO updateDto);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDTO changePasswordDto);
        Task<bool> DeleteUserAsync(User user);
        Task<List<UserProfileDTO>> GetAllUsersAsync();
    }
}

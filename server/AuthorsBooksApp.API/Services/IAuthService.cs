using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Models;

namespace AuthorsBooksApp.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> LoginAsync(LoginDTO loginDto);
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDto);
        string GenerateJwtToken(User user);
    }
}

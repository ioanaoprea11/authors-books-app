using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly ILogService _logService;
        private readonly AppDbContext _context;

        public AuthController(IAuthService authService, IUserService userService, ILogService logService, AppDbContext context)
        {
            _authService = authService;
            _userService = userService;
            _logService = logService;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDTO>> Login(LoginDTO loginDto)
        {
            try
            {
                var result = await _authService.LoginAsync(loginDto);
                
                // Log successful login
                try
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
                    if (user != null)
                    {
                        var userName = $"{user.FirstName} {user.LastName}";
                        await _logService.LogActionAsync(user.UserId, "LOGIN", $"{userName} logged in successfully");
                    }
                }
                catch (Exception logEx)
                {
                    Console.WriteLine($"Failed to log login: {logEx.Message}");
                }
                
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult> Logout()
        {
            try
            {
                // Get current user information for logging
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                var nameClaim = User.FindFirst(ClaimTypes.Name);
                
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    var userName = nameClaim?.Value ?? "Unknown User";
                    
                    // Log the logout action
                    try
                    {
                        await _logService.LogActionAsync(userId, "LOGOUT", $"{userName} logged out successfully");
                    }
                    catch (Exception logEx)
                    {
                        Console.WriteLine($"Failed to log logout: {logEx.Message}");
                    }
                }
                
                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDTO>> Register(RegisterDTO registerDto)
        {
            try
            {
                var result = await _authService.RegisterAsync(registerDto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<UserProfileDTO>> GetProfile()
        {
            try
            {
                var userId = GetCurrentUserId();
                var profile = await _userService.GetUserProfileAsync(userId);
                return Ok(profile);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("profile")]
        [Authorize]
        public async Task<ActionResult> UpdateProfile([FromForm] UpdateUserProfileDTO updateDto)
        {
            try
            {
                // Log the received data
                Console.WriteLine($"Received profile update request:");
                Console.WriteLine($"FirstName: {updateDto.FirstName}");
                Console.WriteLine($"LastName: {updateDto.LastName}");
                Console.WriteLine($"ProfileImage: {(updateDto.ProfileImage != null ? updateDto.ProfileImage.FileName : "null")}");

                var userId = GetCurrentUserId();
                Console.WriteLine($"User ID: {userId}");

                var success = await _userService.UpdateUserProfileAsync(userId, updateDto);
                
                if (success)
                {
                    Console.WriteLine("Profile updated successfully");
                    
                    // Log the profile update action
                    var user = await _context.Users.FindAsync(userId);
                    var userName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown User";
                    await _logService.LogActionAsync(userId, "UPDATE_PROFILE", $"{userName} updated their profile");
                    
                    return Ok(new { message = "Profile updated successfully" });
                }
                else
                {
                    Console.WriteLine("Failed to update profile");
                    return BadRequest("Failed to update profile");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<ActionResult> ChangePassword(ChangePasswordDTO changePasswordDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _userService.ChangePasswordAsync(userId, changePasswordDto);
                
                if (success)
                {
                    // Log the password change action
                    var user = await _context.Users.FindAsync(userId);
                    var userName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown User";
                    await _logService.LogActionAsync(userId, "CHANGE_PASSWORD", $"{userName} changed their password");
                    
                    return Ok(new { message = "Password changed successfully" });
                }
                else
                    return BadRequest("Failed to change password");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("profile")]
        [Authorize]
        public async Task<ActionResult> DeleteProfile()
        {
            try
            {
                var userId = GetCurrentUserId();
                Console.WriteLine($"DeleteProfile called for user ID: {userId}");
                
                // Get user info before deletion for logging
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    Console.WriteLine($"User with ID {userId} not found");
                    return BadRequest("User not found");
                }
                
                var userName = $"{user.FirstName} {user.LastName}";
                Console.WriteLine($"Found user: {userName}");
                
                // Log the account deletion action BEFORE deleting the user
                Console.WriteLine("Logging account deletion action...");
                await _logService.LogActionAsync(userId, "DELETE_ACCOUNT", $"{userName} deleted their account");
                
                // Use the overload that takes the User object directly
                var success = await _userService.DeleteUserAsync(user);
                
                if (success)
                {
                    Console.WriteLine("Account deletion successful");
                    return Ok(new { message = "Account deleted successfully" });
                }
                else
                {
                    Console.WriteLine("Account deletion failed");
                    return BadRequest("Failed to delete account. Check server logs for details.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in DeleteProfile: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return BadRequest($"Failed to delete account: {ex.Message}");
            }
        }

        [HttpGet("users")]
        [AllowAnonymous]
        public async Task<ActionResult<List<UserProfileDTO>>> GetUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;
            throw new UnauthorizedAccessException("Invalid user ID");
        }
    }
}

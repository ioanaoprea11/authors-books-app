using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.DTOs
{
    public class UserProfileDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}

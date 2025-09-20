using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class User
    {
        public int UserId { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        public UserRole Role { get; set; }
        
        public string? ProfileImage { get; set; }
    }
    
    public enum UserRole
    {
        Basic,
        Admin,
        Auditor
    }
}

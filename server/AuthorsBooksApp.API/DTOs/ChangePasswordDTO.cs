using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.DTOs
{
    public class ChangePasswordDTO
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;
        
        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }
}


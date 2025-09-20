using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AuthorsBooksApp.API.DTOs
{
    public class AuthorDTO
    {
        public int AuthorId { get; set; }
        
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        public string Nationality { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public string? ProfileImage { get; set; }
        
        public List<BookDTO> Books { get; set; } = new List<BookDTO>();
    }

    public class CreateAuthorDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        public string Nationality { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public IFormFile? ProfileImage { get; set; }
    }

    public class UpdateAuthorDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        public string Nationality { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public IFormFile? ProfileImage { get; set; }
        
        public bool RemoveImage { get; set; } = false;
    }
}

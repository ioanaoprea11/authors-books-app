using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using AuthorRole = AuthorsBooksApp.API.Models.AuthorRole;

namespace AuthorsBooksApp.API.DTOs
{
    public class BookDTO
    {
        public string ISBN { get; set; } = string.Empty;
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Genre { get; set; } = string.Empty;
        
        public bool IsAdapted { get; set; }
        
        public string? FilmTitle { get; set; }
        
        public string? CoverImage { get; set; }
        
        public string? Description { get; set; }
        
        public List<AuthorBookDTO> Authors { get; set; } = new List<AuthorBookDTO>();
    }

    public class AuthorBookDTO
    {
        public int AuthorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        public AuthorRole Role { get; set; }
    }

    public class CreateBookDTO
    {

        [Required]
        public string ISBN { get; set; } = string.Empty;
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Genre { get; set; } = string.Empty;
        
        public bool IsAdapted { get; set; }
        
        public string? FilmTitle { get; set; }
        
        public IFormFile? CoverImage { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        public AuthorInputDTO MainAuthor { get; set; } = new AuthorInputDTO();
        
        public List<AuthorInputDTO> CoAuthors { get; set; } = new List<AuthorInputDTO>();
    }

    public class AuthorInputDTO
    {
        public int? ExistingAuthorId { get; set; } // If null, create new author
        
        // For new author
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Nationality { get; set; }
        public IFormFile? ProfileImage { get; set; }
    }

    public class UpdateBookDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Genre { get; set; } = string.Empty;
        
        public bool IsAdapted { get; set; }
        
        public string? FilmTitle { get; set; }
        
        public IFormFile? CoverImage { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        public AuthorInputDTO MainAuthor { get; set; } = new AuthorInputDTO();
        
        public List<AuthorInputDTO> CoAuthors { get; set; } = new List<AuthorInputDTO>();
        
        public bool RemoveCoverImage { get; set; } = false;
    }

}

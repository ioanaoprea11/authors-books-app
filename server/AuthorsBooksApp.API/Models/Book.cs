using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class Book
    {
        [Key]
        public string ISBN { get; set; } = string.Empty;
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Genre { get; set; } = string.Empty;
        
        public bool IsAdapted { get; set; }
        
        public string? FilmTitle { get; set; }
        
        public string? CoverImage { get; set; }
        
        public string? Description { get; set; }
        
        // Relația cu Authors
        public ICollection<AuthorBook> AuthorBooks { get; set; } = new List<AuthorBook>();
    }
}

using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class AuthorBook
    {
        [Key]
        public int Id { get; set; }
        
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        
        public string ISBN { get; set; } = string.Empty;
        public Book Book { get; set; } = null!;
        
        [Required]
        public AuthorRole Role { get; set; }
    }
    
    public enum AuthorRole
    {
        Author,
        CoAuthor
    }
}

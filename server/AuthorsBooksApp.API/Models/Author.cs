using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class Author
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

        // Relația cu Books
        public ICollection<AuthorBook> AuthorBooks { get; set; } = new List<AuthorBook>();
    }
}
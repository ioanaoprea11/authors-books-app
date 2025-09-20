using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class RecentlyViewedAuthors
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
    }
}

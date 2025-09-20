using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class RecentlyViewedBooks
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        
        public string ISBN { get; set; } = string.Empty;
        public Book Book { get; set; } = null!;
        
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
    }
}

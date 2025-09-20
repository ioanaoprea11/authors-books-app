using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class Log
    {
        public int Id { get; set; }
        
        public int? UserId { get; set; }
        public User? User { get; set; }
        
        [Required]
        public string Action { get; set; } = string.Empty;
        
        public string? Details { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}

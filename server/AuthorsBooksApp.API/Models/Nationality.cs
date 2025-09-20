using System.ComponentModel.DataAnnotations;

namespace AuthorsBooksApp.API.Models
{
    public class Nationality
    {
        [Key]
        public string Code { get; set; } = string.Empty;
        
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}

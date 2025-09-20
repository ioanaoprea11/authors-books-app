using AuthorsBooksApp.API.Models;
namespace AuthorsBooksApp.API.DTOs
{
    public class LogsResponseDTO
    {
        public List<Log> Logs { get; set; } = new();
        public int TotalLogs { get; set; }
        public int TotalPages { get; set; }
    }
}
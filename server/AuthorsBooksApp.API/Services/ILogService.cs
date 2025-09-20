using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.DTOs;

namespace AuthorsBooksApp.API.Services
{
    public interface ILogService
    {
        Task<LogsResponseDTO> GetLogsAsync(int page, int pageSize, int? userId, string? action, DateTime? fromDate, DateTime? toDate);
        Task LogActionAsync(int userId, string action, string? details = null);
    }
}

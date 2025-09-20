using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using AuthorsBooksApp.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Services
{
    public class LogService : ILogService
    {
        private readonly AppDbContext _context;

        public LogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LogsResponseDTO> GetLogsAsync(int page, int pageSize, int? userId, string? action, DateTime? fromDate, DateTime? toDate)
        {
            Console.WriteLine($"=== GetLogsAsync called ===");
            Console.WriteLine($"page: {page}, pageSize: {pageSize}");
            Console.WriteLine($"userId: {userId}, action: {action}");
            Console.WriteLine($"fromDate: {fromDate}, toDate: {toDate}");

            var query = _context.Logs.AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(l => l.UserId == userId.Value);
            }

            if (!string.IsNullOrEmpty(action))
            {
                query = query.Where(l => l.Action == action);
            }

            if (fromDate.HasValue)
            {
                Console.WriteLine($"Applying fromDate filter: {fromDate.Value}");
                query = query.Where(l => l.Timestamp >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                Console.WriteLine($"Applying toDate filter: {toDate.Value}");
                query = query.Where(l => l.Timestamp <= toDate.Value);
            }

            Console.WriteLine("Executing CountAsync query...");
            var totalCount = await query.CountAsync();
            Console.WriteLine($"Total count: {totalCount}");
            
            Console.WriteLine("Executing main query...");
            var logs = await query
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            Console.WriteLine($"Retrieved {logs.Count} logs");

            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return new LogsResponseDTO
            {
                Logs = logs,
                TotalLogs = totalCount,
                TotalPages = totalPages
            };
        }


        public async Task LogActionAsync(int userId, string action, string? details = null)
        {
            // Check if there's already a similar log in the last 5 seconds
            var recentTime = DateTime.UtcNow.AddSeconds(-5);
            var existingLog = await _context.Logs
                .Where(l => l.UserId == userId && 
                           l.Action == action && 
                           l.Details == details && 
                           l.Timestamp >= recentTime)
                .FirstOrDefaultAsync();

            if (existingLog != null)
            {
                Console.WriteLine($"Duplicate log prevented: {action} by user {userId}");
                return; // Skip logging if duplicate found
            }

            var log = new Log
            {
                UserId = userId,
                Action = action,
                Details = details,
                Timestamp = DateTime.UtcNow
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}

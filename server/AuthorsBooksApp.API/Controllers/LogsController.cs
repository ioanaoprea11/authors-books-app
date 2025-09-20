using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AuthorsBooksApp.API.Services;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly ILogService _logService;

        public LogsController(ILogService logService)
        {
            _logService = logService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> GetLogs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] int? userId = null,
            [FromQuery] string? action = null,
            [FromQuery] string? fromDate = null,
            [FromQuery] string? toDate = null)
        {
            try
            {
                Console.WriteLine($"=== LogsController.GetLogs called ===");
                Console.WriteLine($"page: {page}, pageSize: {pageSize}");
                Console.WriteLine($"userId: {userId}, action: {action}");
                Console.WriteLine($"fromDate: {fromDate}, toDate: {toDate}");
                
                DateTime? parsedFromDate = null;
                DateTime? parsedToDate = null;
                
                if (!string.IsNullOrEmpty(fromDate) && DateTime.TryParse(fromDate, out DateTime fromDateParsed))
                {
                    // Frontend sends local time (Romania+3)
                    parsedFromDate = fromDateParsed.ToUniversalTime();
                    Console.WriteLine($"Parsed fromDate: {parsedFromDate}");
                }
                
                if (!string.IsNullOrEmpty(toDate) && DateTime.TryParse(toDate, out DateTime toDateParsed))
                {
                    // Frontend sends local time (Romania+3)
                    parsedToDate = toDateParsed.ToUniversalTime();
                    Console.WriteLine($"Parsed toDate: {parsedToDate}");
                }
                
                Console.WriteLine("Calling LogService.GetLogsAsync...");
                var data = await _logService.GetLogsAsync(page, pageSize, userId, action, parsedFromDate, parsedToDate);
                Console.WriteLine($"LogService returned {data.Logs?.Count ?? 0} logs");
                
                return Ok(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in GetLogs: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return BadRequest(ex.Message);
            }
        }
    }
}

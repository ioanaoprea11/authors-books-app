using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Data;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecentlyViewedController : ControllerBase
    {
        private readonly IRecentlyViewedService _recentlyViewedService;
        private readonly ILogService _logService;
        private readonly AppDbContext _context;

        public RecentlyViewedController(IRecentlyViewedService recentlyViewedService, ILogService logService, AppDbContext context)
        {
            _recentlyViewedService = recentlyViewedService;
            _logService = logService;
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("User ID not found in token");
        }

        [HttpPost("track-author/{authorId}")]
        public async Task<ActionResult> TrackAuthorView(int authorId)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _recentlyViewedService.TrackAuthorViewAsync(userId, authorId);
                
                // Get user and author information for logging
                var user = await _context.Users.FindAsync(userId);
                var author = await _context.Authors.FindAsync(authorId);
                var userName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown User";
                var authorName = author != null ? $"{author.FirstName} {author.LastName}" : "Unknown Author";
                
                // Log the author view action
                await _logService.LogActionAsync(userId, "VIEW_AUTHOR", $"User {userName} viewed author {authorName} (ID: {authorId})");
                
                return Ok(new { message = "Author view tracked successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPost("track-book/{isbn}")]
        public async Task<ActionResult> TrackBookView(string isbn)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _recentlyViewedService.TrackBookViewAsync(userId, isbn);

                // Get user and book information for logging
                var user = await _context.Users.FindAsync(userId);
                var book = await _context.Books.FindAsync(isbn);
                var userName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown User";
                var bookTitle = book != null ? book.Title : "Unknown Book";
                
                // Log the book view action
                await _logService.LogActionAsync(userId, "VIEW_BOOK", $"{userName} viewed book '{bookTitle}' with ISBN '{isbn}'");
                
                return Ok(new { message = "Book view tracked successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpGet("authors")]
        public async Task<ActionResult<IEnumerable<AuthorDTO>>> GetRecentlyViewedAuthors()
        {
            try
            {
                var userId = GetCurrentUserId();
                var authors = await _recentlyViewedService.GetRecentlyViewedAuthorsAsync(userId, 4);
                
                var authorDtos = authors.Select(author => new AuthorDTO
                {
                    AuthorId = author.AuthorId,
                    FirstName = author.FirstName,
                    LastName = author.LastName,
                    Nationality = author.Nationality,
                    Description = author.Description,
                    ProfileImage = author.ProfileImage
                });

                return Ok(authorDtos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("books")]
        public async Task<ActionResult<IEnumerable<BookDTO>>> GetRecentlyViewedBooks()
        {
            try
            {
                var userId = GetCurrentUserId();
                var books = await _recentlyViewedService.GetRecentlyViewedBooksAsync(userId, 4);
                
                var bookDtos = books.Select(book => new BookDTO
                {
                    ISBN = book.ISBN,
                    Title = book.Title,
                    Genre = book.Genre,
                    IsAdapted = book.IsAdapted,
                    FilmTitle = book.FilmTitle,
                    Description = book.Description,
                    CoverImage = book.CoverImage,
                    Authors = book.AuthorBooks?.Select(ab => new AuthorBookDTO
                    {
                        AuthorId = ab.AuthorId,
                        FirstName = ab.Author?.FirstName ?? "",
                        LastName = ab.Author?.LastName ?? "",
                        Nationality = ab.Author?.Nationality ?? "",
                        Role = ab.Role
                    }).ToList() ?? new List<AuthorBookDTO>()
                });

                return Ok(bookDtos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

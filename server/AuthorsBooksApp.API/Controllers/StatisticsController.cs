using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StatisticsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("books-by-genre")]
        public async Task<ActionResult<IEnumerable<object>>> GetBooksByGenre()
        {
            try
            {
                var genreStats = await _context.Books
                    .GroupBy(b => b.Genre)
                    .Select(g => new
                    {
                        Genre = g.Key,
                        BookCount = g.Count()
                    })
                    .OrderByDescending(x => x.BookCount)
                    .ToListAsync();

                return Ok(genreStats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("authors-by-nationality")]
        public async Task<ActionResult<IEnumerable<object>>> GetAuthorsByNationality()
        {
            try
            {
                var nationalityStats = await _context.Authors
                    .GroupBy(a => a.Nationality)
                    .Select(g => new
                    {
                        Nationality = g.Key,
                        AuthorCount = g.Count()
                    })
                    .OrderByDescending(x => x.AuthorCount)
                    .ToListAsync();

                return Ok(nationalityStats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("author-books-by-id/{authorId}")]
        public async Task<ActionResult<object>> GetAuthorBookCountById(int authorId)
        {
            try
            {
                // Find the specific author by ID
                var author = await _context.Authors
                    .FirstOrDefaultAsync(a => a.AuthorId == authorId);

                if (author == null)
                {
                    return NotFound(new { message = "Author not found" });
                }

                // Get book count for this specific author (only main author, not co-author)
                var bookCount = await _context.AuthorBooks
                    .Where(ab => ab.AuthorId == authorId && ab.Role == AuthorRole.Author)
                    .CountAsync();

                var result = new
                {
                    AuthorId = author.AuthorId,
                    AuthorName = $"{author.FirstName} {author.LastName}",
                    Nationality = author.Nationality,
                    BookCount = bookCount
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

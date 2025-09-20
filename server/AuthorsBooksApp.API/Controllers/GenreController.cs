using Microsoft.AspNetCore.Mvc;
using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenreController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GenreController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/genre
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genre>>> GetGenres()
        {
            try
            {
                var genres = await _context.Genres.ToListAsync();
                return Ok(genres);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving genres", error = ex.Message });
            }
        }

        // GET: api/genre/{code}
        [HttpGet("{code}")]
        public async Task<ActionResult<Genre>> GetGenre(string code)
        {
            try
            {
                var genre = await _context.Genres.FindAsync(code);
                if (genre == null)
                {
                    return NotFound(new { message = "Genre not found" });
                }
                return Ok(genre);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving genre", error = ex.Message });
            }
        }

        // POST: api/genre
        [HttpPost]
        public async Task<ActionResult<Genre>> CreateGenre(Genre genre)
        {
            try
            {
                if (string.IsNullOrEmpty(genre.Code) || string.IsNullOrEmpty(genre.Name))
                {
                    return BadRequest(new { message = "Code and Name are required" });
                }

                // Check if genre with same code already exists
                var existingGenre = await _context.Genres.FindAsync(genre.Code);
                if (existingGenre != null)
                {
                    return Conflict(new { message = "Genre with this code already exists" });
                }

                _context.Genres.Add(genre);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetGenre), new { code = genre.Code }, genre);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating genre", error = ex.Message });
            }
        }

        // PUT: api/genre/{code}
        [HttpPut("{code}")]
        public async Task<IActionResult> UpdateGenre(string code, Genre genre)
        {
            try
            {
                if (code != genre.Code)
                {
                    return BadRequest(new { message = "Code mismatch" });
                }

                var existingGenre = await _context.Genres.FindAsync(code);
                if (existingGenre == null)
                {
                    return NotFound(new { message = "Genre not found" });
                }

                existingGenre.Name = genre.Name;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating genre", error = ex.Message });
            }
        }

        // DELETE: api/genre/{code}
        [HttpDelete("{code}")]
        public async Task<IActionResult> DeleteGenre(string code)
        {
            try
            {
                var genre = await _context.Genres.FindAsync(code);
                if (genre == null)
                {
                    return NotFound(new { message = "Genre not found" });
                }

                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting genre", error = ex.Message });
            }
        }
    }
}

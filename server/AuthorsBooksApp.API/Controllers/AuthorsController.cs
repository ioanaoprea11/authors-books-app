using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Services;
using AuthorsBooksApp.API.Data;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        private readonly ILogService _logService;
        private readonly AppDbContext _context;

        public AuthorsController(IAuthorService authorService, ILogService logService, AppDbContext context)
        {
            _authorService = authorService;
            _logService = logService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDTO>>> GetAllAuthors()
        {
            try
            {
                var authors = await _authorService.GetAllAuthorsAsync();
                return Ok(authors);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDTO>> GetAuthor(int id)
        {
            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                if (author == null)
                    return NotFound("Author not found");


                return Ok(author);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<AuthorDTO>> CreateAuthor([FromForm] CreateAuthorDTO createAuthorDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var author = await _authorService.CreateAuthorAsync(createAuthorDto);
                
                // Get user information for logging
                var user = await _context.Users.FindAsync(userId);
                var userName = user != null ? $"{user.FirstName} {user.LastName}" : $"User {userId}";
                
                // Log the author creation
                await _logService.LogActionAsync(userId, "CREATE_AUTHOR", 
                    $"Author {author.FirstName} {author.LastName} was created by {userName}");
                
                return CreatedAtAction(nameof(GetAuthor), new { id = author.AuthorId }, author);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("update/{id}")]
        [Authorize]
        public async Task<ActionResult<AuthorDTO>> UpdateAuthor(int id, [FromForm] UpdateAuthorDTO updateAuthorDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var author = await _authorService.UpdateAuthorAsync(id, updateAuthorDto);
                if (author == null)
                    return NotFound("Author not found");

                // Get user information for logging
                var user = await _context.Users.FindAsync(userId);
                var userName = user != null ? $"{user.FirstName} {user.LastName}" : $"User {userId}";
                
                // Log the author update
                await _logService.LogActionAsync(userId, "UPDATE_AUTHOR", 
                    $"Author {author.FirstName} {author.LastName} was updated by {userName}");

                return Ok(author);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/image")]
        public async Task<ActionResult<AuthorDTO>> UpdateAuthorImage(int id, [FromForm] IFormFile profileImage)
        {
            try
            {
                var author = await _authorService.UpdateAuthorImageAsync(id, profileImage);
                if (author == null)
                    return NotFound("Author not found");

                return Ok(author);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> DeleteAuthor(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                
                // Get author information before deleting for logging
                var author = await _authorService.GetAuthorByIdAsync(id);
                if (author == null)
                    return NotFound("Author not found");
                
                var result = await _authorService.DeleteAuthorAsync(id);
                if (!result)
                    return NotFound("Author not found");

                // Get user information for logging
                var user = await _context.Users.FindAsync(userId);
                var userName = user != null ? $"{user.FirstName} {user.LastName}" : $"User {userId}";
                
                // Log the author deletion
                await _logService.LogActionAsync(userId, "DELETE_AUTHOR", 
                    $"Author {author.FirstName} {author.LastName} was deleted by {userName}");

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<AuthorDTO>>> SearchAuthors([FromQuery] string q)
        {
            try
            {
                if (string.IsNullOrEmpty(q))
                    return BadRequest("Search term is required");

                var authors = await _authorService.SearchAuthorsAsync(q);
                return Ok(authors);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("nationality/{nationality}")]
        public async Task<ActionResult<IEnumerable<AuthorDTO>>> GetAuthorsByNationality(string nationality)
        {
            try
            {
                var authors = await _authorService.GetAuthorsByNationalityAsync(nationality);
                return Ok(authors);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;
            throw new UnauthorizedAccessException("Invalid user ID");
        }
    }
}

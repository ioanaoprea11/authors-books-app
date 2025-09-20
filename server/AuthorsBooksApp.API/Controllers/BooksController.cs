using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthorsBooksApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogService _logService;

        public BooksController(IBookService bookService, ILogService logService)
        {
            _bookService = bookService;
            _logService = logService;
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

        private string GetCurrentUserName()
        {
            var nameClaim = User.FindFirst(ClaimTypes.Name);
            return nameClaim?.Value ?? "Unknown User";
        }


        [HttpPost]
        public async Task<ActionResult<BookDTO>> CreateBook([FromForm] string title, [FromForm] string genre, [FromForm] string isAdapted, [FromForm] string? filmTitle, [FromForm] string? description, [FromForm] IFormFile? coverImage, [FromForm] string? mainAuthorExistingId, [FromForm] string? mainAuthorFirstName, [FromForm] string? mainAuthorLastName, [FromForm] string? mainAuthorNationality, [FromForm] string? coAuthorsFirstName, [FromForm] string? coAuthorsLastName, [FromForm] string? coAuthorsNationality, [FromForm] string? coAuthorsExistingId, [FromForm] string? isbn)
        {
            try
            {
                Console.WriteLine($"=== CREATE BOOK REQUEST ===");
                Console.WriteLine($"Title: '{title}'");
                Console.WriteLine($"Genre: '{genre}'");
                Console.WriteLine($"IsAdapted: '{isAdapted}'");
                Console.WriteLine($"FilmTitle: '{filmTitle}'");
                Console.WriteLine($"Description: '{description}'");
                Console.WriteLine($"CoverImage: {(coverImage != null ? "Present" : "Null")}");
                Console.WriteLine($"MainAuthorExistingId: '{mainAuthorExistingId}'");
                Console.WriteLine($"MainAuthorFirstName: '{mainAuthorFirstName}'");
                Console.WriteLine($"MainAuthorLastName: '{mainAuthorLastName}'");
                Console.WriteLine($"MainAuthorNationality: '{mainAuthorNationality}'");
                Console.WriteLine($"CoAuthorsFirstName: '{coAuthorsFirstName}'");
                Console.WriteLine($"CoAuthorsLastName: '{coAuthorsLastName}'");
                Console.WriteLine($"CoAuthorsNationality: '{coAuthorsNationality}'");
                Console.WriteLine($"CoAuthorsExistingId: '{coAuthorsExistingId}'");

                // Validation
                if (string.IsNullOrEmpty(title))
                {
                    Console.WriteLine("ERROR: Title is required");
                    return BadRequest(new { message = "Title is required" });
                }

                if (string.IsNullOrEmpty(genre))
                {
                    Console.WriteLine("ERROR: Genre is required");
                    return BadRequest(new { message = "Genre is required" });
                }

                if (string.IsNullOrEmpty(mainAuthorFirstName) || string.IsNullOrEmpty(mainAuthorLastName))
                {
                    Console.WriteLine("ERROR: Main author name is required");
                    return BadRequest(new { message = "Main author name is required" });
                }

                // Create co-authors list
                var coAuthorsList = new List<AuthorInputDTO>();
                if (!string.IsNullOrEmpty(coAuthorsFirstName) && !string.IsNullOrEmpty(coAuthorsLastName))
                {
                    coAuthorsList.Add(new AuthorInputDTO
                    {
                        ExistingAuthorId = !string.IsNullOrEmpty(coAuthorsExistingId) ? int.Parse(coAuthorsExistingId) : null,
                        FirstName = coAuthorsFirstName,
                        LastName = coAuthorsLastName,
                        Nationality = coAuthorsNationality ?? ""
                    });
                }

                var createBookDto = new CreateBookDTO
                {
                    ISBN = isbn ?? "",
                    Title = title,
                    Genre = genre,
                    IsAdapted = bool.Parse(isAdapted),
                    FilmTitle = filmTitle,
                    Description = description,
                    CoverImage = coverImage,
                    MainAuthor = new AuthorInputDTO
                    {
                        ExistingAuthorId = !string.IsNullOrEmpty(mainAuthorExistingId) ? int.Parse(mainAuthorExistingId) : null,
                        FirstName = mainAuthorFirstName,
                        LastName = mainAuthorLastName,
                        Nationality = mainAuthorNationality
                    },
                    CoAuthors = coAuthorsList
                };

                Console.WriteLine("Calling BookService.CreateBookAsync...");
                var book = await _bookService.CreateBookAsync(createBookDto);
                if (book == null)
                {
                    Console.WriteLine("ERROR: BookService returned null");
                    return BadRequest(new { message = "Failed to create book" });
                }


                Console.WriteLine("Book created successfully!");
                
                // Log the book creation
                try
                {
                    var userId = GetCurrentUserId();
                    var userName = GetCurrentUserName();
                    var details = $"{userName} created book '{title}' with ISBN '{isbn}'";
                    
                    // Check if new authors were added
                    var newAuthors = new List<string>();
                    if (!string.IsNullOrEmpty(mainAuthorFirstName) && !string.IsNullOrEmpty(mainAuthorLastName))
                    {
                        newAuthors.Add($"{mainAuthorFirstName} {mainAuthorLastName}");
                    }
                    if (!string.IsNullOrEmpty(coAuthorsFirstName) && !string.IsNullOrEmpty(coAuthorsLastName))
                    {
                        newAuthors.Add($"{coAuthorsFirstName} {coAuthorsLastName}");
                    }
                    
                    if (newAuthors.Any())
                    {
                        details += $" and added new authors: {string.Join(", ", newAuthors)}";
                    }
                    
                    await _logService.LogActionAsync(userId, "CREATE_BOOK", details);
                }
                catch (Exception logEx)
                {
                    Console.WriteLine($"Failed to log book creation: {logEx.Message}");
                }
                
                return Ok(book);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CreateBook: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("{isbn}")]
        [AllowAnonymous]
        public async Task<ActionResult<BookDTO>> GetBook(string isbn)
        {
            try
            {
                var book = await _bookService.GetBookByIsbnAsync(isbn);
                if (book == null)
                    return NotFound(new { message = "Book not found" });

                return Ok(book);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<BookDTO>>> GetAllBooks()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{isbn}")]
        [HttpPost("update/{isbn}")]
        public async Task<ActionResult<BookDTO>> UpdateBook(string isbn, [FromForm] string title, [FromForm] string genre, [FromForm] string isAdapted, [FromForm] string? filmTitle, [FromForm] string? description, [FromForm] IFormFile? coverImage, [FromForm] string? mainAuthorExistingId, [FromForm] string? mainAuthorFirstName, [FromForm] string? mainAuthorLastName, [FromForm] string? mainAuthorNationality, [FromForm] List<string>? coAuthorsFirstName, [FromForm] List<string>? coAuthorsLastName, [FromForm] List<string>? coAuthorsNationality, [FromForm] List<string>? coAuthorsExistingId)
        {
            try
            {
                Console.WriteLine($"=== UPDATE BOOK REQUEST ===");
                Console.WriteLine($"ISBN: '{isbn}'");
                Console.WriteLine($"Title: '{title}'");
                Console.WriteLine($"Genre: '{genre}'");
                Console.WriteLine($"IsAdapted: '{isAdapted}'");
                Console.WriteLine($"FilmTitle: '{filmTitle}'");
                Console.WriteLine($"Description: '{description}'");
                Console.WriteLine($"CoverImage: {(coverImage != null ? "Present" : "Not present")}");
                Console.WriteLine($"MainAuthorExistingId: '{mainAuthorExistingId}'");
                Console.WriteLine($"MainAuthorFirstName: '{mainAuthorFirstName}'");
                Console.WriteLine($"MainAuthorLastName: '{mainAuthorLastName}'");
                Console.WriteLine($"MainAuthorNationality: '{mainAuthorNationality}'");
                Console.WriteLine($"CoAuthorsFirstName: {(coAuthorsFirstName != null ? string.Join(", ", coAuthorsFirstName) : "null")}");
                Console.WriteLine($"CoAuthorsLastName: {(coAuthorsLastName != null ? string.Join(", ", coAuthorsLastName) : "null")}");
                Console.WriteLine($"CoAuthorsNationality: {(coAuthorsNationality != null ? string.Join(", ", coAuthorsNationality) : "null")}");
                Console.WriteLine($"CoAuthorsExistingId: {(coAuthorsExistingId != null ? string.Join(", ", coAuthorsExistingId) : "null")}");

                // Create UpdateBookDTO
                var updateBookDto = new UpdateBookDTO
                {
                    Title = title,
                    Genre = genre,
                    IsAdapted = bool.Parse(isAdapted),
                    FilmTitle = filmTitle,
                    Description = description,
                    CoverImage = coverImage,
                    MainAuthor = new AuthorInputDTO
                    {
                        ExistingAuthorId = !string.IsNullOrEmpty(mainAuthorExistingId) ? int.Parse(mainAuthorExistingId) : null,
                        FirstName = mainAuthorFirstName ?? "",
                        LastName = mainAuthorLastName ?? "",
                        Nationality = mainAuthorNationality ?? ""
                    },
                    CoAuthors = new List<AuthorInputDTO>()
                };

                // Process co-authors
                if (coAuthorsFirstName != null && coAuthorsLastName != null && coAuthorsNationality != null)
                {
                    for (int i = 0; i < coAuthorsFirstName.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(coAuthorsFirstName[i]) && !string.IsNullOrEmpty(coAuthorsLastName[i]))
                        {
                            updateBookDto.CoAuthors.Add(new AuthorInputDTO
                            {
                                ExistingAuthorId = (coAuthorsExistingId != null && i < coAuthorsExistingId.Count && !string.IsNullOrEmpty(coAuthorsExistingId[i])) 
                                    ? int.Parse(coAuthorsExistingId[i]) : null,
                                FirstName = coAuthorsFirstName[i],
                                LastName = coAuthorsLastName[i],
                                Nationality = i < coAuthorsNationality.Count ? coAuthorsNationality[i] : ""
                            });
                        }
                    }
                }

                var book = await _bookService.UpdateBookAsync(isbn, updateBookDto);
                if (book == null)
                    return NotFound(new { message = "Book not found" });

                // Log the book update
                try
                {
                    var userId = GetCurrentUserId();
                    var userName = GetCurrentUserName();
                    var details = $"{userName} updated book '{title}' with ISBN '{isbn}'";
                    await _logService.LogActionAsync(userId, "UPDATE_BOOK", details);
                }
                catch (Exception logEx)
                {
                    Console.WriteLine($"Failed to log book update: {logEx.Message}");
                }

                return Ok(book);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating book: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{isbn}")]
        public async Task<ActionResult> DeleteBook(string isbn)
        {
            try
            {
                // Get book details before deletion for logging
                var book = await _bookService.GetBookByIsbnAsync(isbn);
                if (book == null)
                    return NotFound(new { message = "Book not found" });

                var result = await _bookService.DeleteBookAsync(isbn);
                if (!result)
                    return NotFound(new { message = "Book not found" });

                // Log the book deletion
                try
                {
                    var userId = GetCurrentUserId();
                    var userName = GetCurrentUserName();
                    var details = $"{userName} deleted book '{book.Title}' with ISBN '{isbn}'";
                    await _logService.LogActionAsync(userId, "DELETE_BOOK", details);
                }
                catch (Exception logEx)
                {
                    Console.WriteLine($"Failed to log book deletion: {logEx.Message}");
                }

                return Ok(new { message = "Book deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("authors/search")]
        [AllowAnonymous]
        public async Task<ActionResult<List<AuthorDTO>>> SearchAuthors([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrEmpty(searchTerm))
                    return BadRequest(new { message = "Search term is required" });

                var authors = await _bookService.SearchAuthorsAsync(searchTerm);
                return Ok(authors);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("authors/{authorId}")]
        public async Task<ActionResult<AuthorDTO>> GetAuthor(int authorId)
        {
            try
            {
                var author = await _bookService.GetAuthorByIdAsync(authorId);
                if (author == null)
                    return NotFound(new { message = "Author not found" });


                return Ok(author);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}


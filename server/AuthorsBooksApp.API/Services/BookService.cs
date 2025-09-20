using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Models;
using Microsoft.EntityFrameworkCore;
using AuthorRole = AuthorsBooksApp.API.Models.AuthorRole;

namespace AuthorsBooksApp.API.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IAuthorService _authorService;

        public BookService(AppDbContext context, ICloudinaryService cloudinaryService, IAuthorService authorService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
            _authorService = authorService;
        }

        public async Task<BookDTO?> CreateBookAsync(CreateBookDTO createBookDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Console.WriteLine($"Creating book: {createBookDto.Title}");

                // Get main author nationality for ISBN generation
                string? mainAuthorNationalityCode = null;
                if (createBookDto.MainAuthor.ExistingAuthorId.HasValue)
                {
                    // Get nationality code from existing author
                    var existingAuthor = await _context.Authors.FindAsync(createBookDto.MainAuthor.ExistingAuthorId.Value);
                    if (existingAuthor != null)
                    {
                        mainAuthorNationalityCode = existingAuthor.Nationality; // Already has the code (e.g., "982")
                    }
                }
                else
                {
                    // For new author, check if nationality is already a code or needs lookup by name
                    Console.WriteLine($"Looking for nationality: '{createBookDto.MainAuthor.Nationality}'");
                    
                    // First try to find by code (if it's already a code)
                    var nationalityByCode = await _context.Nationalities
                        .FirstOrDefaultAsync(n => n.Code == createBookDto.MainAuthor.Nationality);
                    
                    if (nationalityByCode != null)
                    {
                        Console.WriteLine($"Found nationality by code: {nationalityByCode.Name} with code: {nationalityByCode.Code}");
                        mainAuthorNationalityCode = nationalityByCode.Code;
                    }
                    else
                    {
                        // If not found by code, try by name
                        var nationalityByName = await _context.Nationalities
                            .FirstOrDefaultAsync(n => n.Name == createBookDto.MainAuthor.Nationality);
                        if (nationalityByName != null)
                        {
                            Console.WriteLine($"Found nationality by name: {nationalityByName.Name} with code: {nationalityByName.Code}");
                            mainAuthorNationalityCode = nationalityByName.Code;
                        }
                        else
                        {
                            Console.WriteLine($"Nationality not found: '{createBookDto.MainAuthor.Nationality}'");
                            mainAuthorNationalityCode = "000";
                        }
                    }
                }


                // Create book entity
                var book = new Book
                {
                    ISBN = createBookDto.ISBN,
                    Title = createBookDto.Title,
                    Genre = createBookDto.Genre,
                    IsAdapted = createBookDto.IsAdapted,
                    FilmTitle = createBookDto.FilmTitle,
                    Description = createBookDto.Description
                };

                // Handle cover image upload
                if (createBookDto.CoverImage != null && createBookDto.CoverImage.Length > 0)
                {
                    try
                    {
                        var coverImageUrl = await _cloudinaryService.UploadImageAsync(createBookDto.CoverImage);
                        book.CoverImage = coverImageUrl;
                        Console.WriteLine($"Uploaded cover image: {coverImageUrl}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error uploading cover image: {ex.Message}");
                        throw new InvalidOperationException($"Failed to upload cover image: {ex.Message}");
                    }
                }

                // Add book to context
                _context.Books.Add(book);

                // Handle main author
                var mainAuthor = await GetOrCreateAuthorAsync(createBookDto.MainAuthor, AuthorRole.Author);
                if (mainAuthor == null)
                {
                    throw new InvalidOperationException("Failed to create or find main author");
                }

                Console.WriteLine($"Main author details:");
                Console.WriteLine($"  AuthorId: {mainAuthor.AuthorId}");
                Console.WriteLine($"  FirstName: {mainAuthor.FirstName}");
                Console.WriteLine($"  LastName: {mainAuthor.LastName}");

                // Create main author relationship
                var mainAuthorBook = new AuthorBook
                {
                    Id = 0, // Let auto-increment handle this
                    AuthorId = mainAuthor.AuthorId,
                    ISBN = createBookDto.ISBN,
                    Role = AuthorRole.Author
                };
                Console.WriteLine($"Creating main author relationship:");
                Console.WriteLine($"  Id: {mainAuthorBook.Id}");
                Console.WriteLine($"  AuthorId: {mainAuthorBook.AuthorId}");
                Console.WriteLine($"  ISBN: {mainAuthorBook.ISBN}");
                Console.WriteLine($"  Role: {mainAuthorBook.Role}");
                
                _context.AuthorBooks.Add(mainAuthorBook);

                // Handle co-authors
                foreach (var coAuthorDto in createBookDto.CoAuthors)
                {
                    var coAuthor = await GetOrCreateAuthorAsync(coAuthorDto, AuthorRole.CoAuthor);
                    if (coAuthor != null)
                    {
                        Console.WriteLine($"Co-author details:");
                        Console.WriteLine($"  AuthorId: {coAuthor.AuthorId}");
                        Console.WriteLine($"  FirstName: {coAuthor.FirstName}");
                        Console.WriteLine($"  LastName: {coAuthor.LastName}");
                        
                        var coAuthorBook = new AuthorBook
                        {
                            Id = 0, // Let auto-increment handle this
                            AuthorId = coAuthor.AuthorId,
                            ISBN = createBookDto.ISBN,
                            Role = AuthorRole.CoAuthor
                        };
                        Console.WriteLine($"Creating co-author relationship:");
                        Console.WriteLine($"  Id: {coAuthorBook.Id}");
                        Console.WriteLine($"  AuthorId: {coAuthorBook.AuthorId}");
                        Console.WriteLine($"  ISBN: {coAuthorBook.ISBN}");
                        Console.WriteLine($"  Role: {coAuthorBook.Role}");
                        
                        _context.AuthorBooks.Add(coAuthorBook);
                    }
                }

                // Save all changes
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                Console.WriteLine($"Successfully created book with ISBN: {createBookDto.ISBN}");

                // Return the created book
                return await GetBookByIsbnAsync(createBookDto.ISBN);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error creating book: {ex.Message}");
                throw new InvalidOperationException($"Failed to create book: {ex.Message}");
            }
        }

        public async Task<BookDTO?> GetBookByIsbnAsync(string isbn)
        {
            try
            {
                var book = await _context.Books
                    .Include(b => b.AuthorBooks)
                        .ThenInclude(ab => ab.Author)
                    .FirstOrDefaultAsync(b => b.ISBN == isbn);

                if (book == null)
                    return null;

                // Get genre name from code
                var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Code == book.Genre);
                var genreName = genre?.Name ?? book.Genre;

                return new BookDTO
                {
                    ISBN = book.ISBN,
                    Title = book.Title,
                    Genre = genreName,
                    IsAdapted = book.IsAdapted,
                    FilmTitle = book.FilmTitle,
                    CoverImage = book.CoverImage,
                    Description = book.Description,
                    Authors = book.AuthorBooks
                        .OrderBy(ab => ab.Role)
                        .Select(ab => new AuthorBookDTO
                        {
                            AuthorId = ab.Author.AuthorId,
                            FirstName = ab.Author.FirstName,
                            LastName = ab.Author.LastName,
                            Nationality = ab.Author.Nationality,
                            ProfileImage = ab.Author.ProfileImage,
                            Role = ab.Role,
                        }).ToList()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting book by ISBN: {ex.Message}");
                return null;
            }
        }

        public async Task<List<BookDTO>> GetAllBooksAsync()
        {
            try
            {
                var books = await _context.Books
                    .Include(b => b.AuthorBooks)
                        .ThenInclude(ab => ab.Author)
                    .ToListAsync();

                // Get all genres for efficient lookup
                var genres = await _context.Genres.ToListAsync();
                var genreLookup = genres.ToDictionary(g => g.Code, g => g.Name);

                return books.Select(book => new BookDTO
                {
                    ISBN = book.ISBN,
                    Title = book.Title,
                    Genre = genreLookup.ContainsKey(book.Genre) ? genreLookup[book.Genre] : book.Genre,
                    IsAdapted = book.IsAdapted,
                    FilmTitle = book.FilmTitle,
                    CoverImage = book.CoverImage,
                    Description = book.Description,
                    Authors = book.AuthorBooks
                        .OrderBy(ab => ab.Role)
                        .Select(ab => new AuthorBookDTO
                        {
                            AuthorId = ab.Author.AuthorId,
                            FirstName = ab.Author.FirstName,
                            LastName = ab.Author.LastName,
                            Nationality = ab.Author.Nationality,
                            ProfileImage = ab.Author.ProfileImage,
                            Role = ab.Role,
                        }).ToList()
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all books: {ex.Message}");
                return new List<BookDTO>();
            }
        }

        public async Task<BookDTO?> UpdateBookAsync(string isbn, UpdateBookDTO updateBookDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Console.WriteLine($"Updating book with ISBN: {isbn}");

                var book = await _context.Books
                    .Include(b => b.AuthorBooks)
                    .FirstOrDefaultAsync(b => b.ISBN == isbn);

                if (book == null)
                {
                    Console.WriteLine($"Book with ISBN {isbn} not found");
                    return null;
                }

                // Update book properties
                book.Title = updateBookDto.Title;
                book.Genre = updateBookDto.Genre;
                book.IsAdapted = updateBookDto.IsAdapted;
                book.FilmTitle = updateBookDto.FilmTitle;
                book.Description = updateBookDto.Description;

                // Handle cover image
                if (updateBookDto.RemoveCoverImage)
                {
                    if (!string.IsNullOrEmpty(book.CoverImage))
                    {
                        try
                        {
                            var oldPublicId = _cloudinaryService.ExtractPublicIdFromUrl(book.CoverImage);
                            await _cloudinaryService.DeleteImageAsync(oldPublicId);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Warning: Failed to delete old cover image: {ex.Message}");
                        }
                    }
                    book.CoverImage = null;
                }
                else if (updateBookDto.CoverImage != null && updateBookDto.CoverImage.Length > 0)
                {
                    try
                    {
                        // Delete old cover image if exists
                        if (!string.IsNullOrEmpty(book.CoverImage))
                        {
                            var oldPublicId = _cloudinaryService.ExtractPublicIdFromUrl(book.CoverImage);
                            await _cloudinaryService.DeleteImageAsync(oldPublicId);
                        }

                        // Upload new cover image
                        var newCoverImageUrl = await _cloudinaryService.UploadImageAsync(updateBookDto.CoverImage);
                        book.CoverImage = newCoverImageUrl;
                        Console.WriteLine($"Updated cover image: {newCoverImageUrl}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating cover image: {ex.Message}");
                        throw new InvalidOperationException($"Failed to update cover image: {ex.Message}");
                    }
                }

                // Remove existing author relationships
                _context.AuthorBooks.RemoveRange(book.AuthorBooks);

                // Handle main author
                var mainAuthor = await GetOrCreateAuthorAsync(updateBookDto.MainAuthor, AuthorRole.Author);
                if (mainAuthor == null)
                {
                    throw new InvalidOperationException("Failed to create or find main author");
                }

                // Create main author relationship
                var mainAuthorBook = new AuthorBook
                {
                    Id = 0, // Let auto-increment handle this
                    AuthorId = mainAuthor.AuthorId,
                    ISBN = isbn,
                    Role = AuthorRole.Author
                };
                _context.AuthorBooks.Add(mainAuthorBook);

                // Handle co-authors
                foreach (var coAuthorDto in updateBookDto.CoAuthors)
                {
                    var coAuthor = await GetOrCreateAuthorAsync(coAuthorDto, AuthorRole.CoAuthor);
                    if (coAuthor != null)
                    {
                        var coAuthorBook = new AuthorBook
                        {
                            Id = 0, // Let auto-increment handle this
                            AuthorId = coAuthor.AuthorId,
                            ISBN = isbn,
                            Role = AuthorRole.CoAuthor
                        };
                        _context.AuthorBooks.Add(coAuthorBook);
                    }
                }

                // Save changes
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                Console.WriteLine($"Successfully updated book with ISBN: {isbn}");

                return await GetBookByIsbnAsync(isbn);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error updating book: {ex.Message}");
                throw new InvalidOperationException($"Failed to update book: {ex.Message}");
            }
        }

        public async Task<bool> DeleteBookAsync(string isbn)
        {
            try
            {
                var book = await _context.Books
                    .Include(b => b.AuthorBooks)
                    .FirstOrDefaultAsync(b => b.ISBN == isbn);

                if (book == null)
                    return false;

                // Delete cover image from Cloudinary if exists
                if (!string.IsNullOrEmpty(book.CoverImage))
                {
                    try
                    {
                        var publicId = _cloudinaryService.ExtractPublicIdFromUrl(book.CoverImage);
                        await _cloudinaryService.DeleteImageAsync(publicId);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Warning: Failed to delete cover image: {ex.Message}");
                    }
                }

                // Remove author relationships
                _context.AuthorBooks.RemoveRange(book.AuthorBooks);

                // Remove book
                _context.Books.Remove(book);

                await _context.SaveChangesAsync();
                Console.WriteLine($"Successfully deleted book with ISBN: {isbn}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting book: {ex.Message}");
                return false;
            }
        }

        public async Task<List<AuthorDTO>> SearchAuthorsAsync(string searchTerm)
        {
            try
            {
                var authors = await _context.Authors
                    .Where(a => a.FirstName.Contains(searchTerm) || 
                               a.LastName.Contains(searchTerm) ||
                               (a.FirstName + " " + a.LastName).Contains(searchTerm))
                    .Take(10)
                    .Select(a => new AuthorDTO
                    {
                        AuthorId = a.AuthorId,
                        FirstName = a.FirstName,
                        LastName = a.LastName,
                        Nationality = a.Nationality,
                        Description = a.Description,
                        ProfileImage = a.ProfileImage
                    })
                    .ToListAsync();

                return authors;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching authors: {ex.Message}");
                return new List<AuthorDTO>();
            }
        }

        public async Task<AuthorDTO?> GetAuthorByIdAsync(int authorId)
        {
            try
            {
                var author = await _context.Authors.FindAsync(authorId);
                if (author == null)
                    return null;

                return new AuthorDTO
                {
                    AuthorId = author.AuthorId,
                    FirstName = author.FirstName,
                    LastName = author.LastName,
                    Nationality = author.Nationality,
                    Description = author.Description,
                    ProfileImage = author.ProfileImage
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting author by ID: {ex.Message}");
                return null;
            }
        }

        private async Task<AuthorDTO?> GetOrCreateAuthorAsync(AuthorInputDTO authorInput, AuthorRole role)
        {
            try
            {
                // If existing author ID is provided, return that author
                if (authorInput.ExistingAuthorId.HasValue && role == AuthorRole.Author)
                {
                    return await GetAuthorByIdAsync(authorInput.ExistingAuthorId.Value);
                }

                // Check if author with same first name, last name, and nationality already exists
                var existingAuthor = await _context.Authors
                    .FirstOrDefaultAsync(a => 
                        (a.FirstName ?? "").ToLower() == (authorInput.FirstName ?? "").ToLower() &&
                        (a.LastName ?? "").ToLower() == (authorInput.LastName ?? "").ToLower() &&
                        (a.Nationality ?? "").ToLower() == (authorInput.Nationality ?? "").ToLower());

                if (existingAuthor != null && role == AuthorRole.Author)
                {
                    throw new InvalidOperationException($"Author '{authorInput.FirstName} {authorInput.LastName}' with this nationality already exists. Please select the existing author instead of creating a new one.");
                }
                else if (existingAuthor != null && role == AuthorRole.CoAuthor)
                {
                    return await GetAuthorByIdAsync(existingAuthor.AuthorId);
                }

                // Create new author
                if (string.IsNullOrEmpty(authorInput.FirstName) || 
                    string.IsNullOrEmpty(authorInput.LastName) || 
                    string.IsNullOrEmpty(authorInput.Nationality))
                {
                    Console.WriteLine("Missing required author information");
                    return null;
                }

                // Create new author directly in the context
                var author = new Author
                {
                    FirstName = authorInput.FirstName,
                    LastName = authorInput.LastName,
                    Nationality = authorInput.Nationality,
                    Description = "No information about this author!", // Default empty description
                    ProfileImage = null // Handle image upload separately if needed
                };

                _context.Authors.Add(author);
                await _context.SaveChangesAsync(); // Save immediately to get AuthorId

                return new AuthorDTO
                {
                    AuthorId = author.AuthorId,
                    FirstName = author.FirstName,
                    LastName = author.LastName,
                    Nationality = author.Nationality,
                    Description = author.Description,
                    ProfileImage = author.ProfileImage
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting or creating author: {ex.Message}");
                throw; // Re-throw the exception so it can be handled by the calling method
            }
        }

        private async Task<string> GenerateISBNAsync(string? nationalityCode = null)
        {
            // Generate a unique ISBN
            string isbn;
            bool isUnique;
            
            do
            {
                // Prefix (3 cifre): 978 sau 979
                var prefix = Random.Shared.Next(0, 2) == 0 ? "978" : "979";
                
                // Identificator țară (3 cifre) - obținut din baza de date
                var countryCode = await GetCountryCodeFromDatabaseAsync(nationalityCode);
                
                // Identificator publicație (6 cifre) - generat aleator
                var publicationId = Random.Shared.Next(0, 1000000).ToString("D6");
                
                // Primele 12 cifre pentru calcularea cifrei de control
                var first12 = prefix + countryCode + publicationId;
                
                // Calcularea cifrei de control (suma primelor 12 cifre modulo 13)
                var sum = 0;
                for (var i = 0; i < 12; i++)
                {
                    sum += int.Parse(first12[i].ToString()) * (i % 2 == 0 ? 1 : 3);
                }
                var checkDigit = (10 - (sum % 10)) % 10;
                
                isbn = first12 + checkDigit;
                
                // Check if ISBN is unique
                isUnique = !await _context.Books.AnyAsync(b => b.ISBN == isbn);
            } while (!isUnique);

            return isbn;
        }

        private async Task<string> GetCountryCodeFromDatabaseAsync(string nationalityCode)
        {
            try
            {
                Console.WriteLine($"GetCountryCodeFromDatabaseAsync called with: '{nationalityCode}'");
                
                if (string.IsNullOrEmpty(nationalityCode))
                {
                    Console.WriteLine("Nationality code is null or empty, returning 000");
                    return "000"; // Default pentru naționalități necunoscute
                }

                // Verifică dacă codul există în baza de date
                var nationality = await _context.Nationalities
                    .FirstOrDefaultAsync(n => n.Code == nationalityCode);

                if (nationality != null)
                {
                    Console.WriteLine($"Found nationality: {nationality.Name} with code: {nationality.Code}");
                    return nationality.Code; // Returnează codul din baza de date
                }

                Console.WriteLine($"Nationality not found for code: {nationalityCode}");
                return "000"; // Default dacă nu se găsește
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting country code from database: {ex.Message}");
                return "000"; // Default în caz de eroare
            }
        }
    }
}

using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.DTOs;
using AuthorsBooksApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ILogService _logService;

        public AuthorService(AppDbContext context, ICloudinaryService cloudinaryService, ILogService logService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
            _logService = logService;
        }

        public async Task<IEnumerable<AuthorDTO>> GetAllAuthorsAsync()
        {
            var authors = await _context.Authors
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

        public async Task<AuthorDTO?> GetAuthorByIdAsync(int id)
        {
            var author = await _context.Authors
                .Where(a => a.AuthorId == id)
                .Include(a => a.AuthorBooks)
                    .ThenInclude(ab => ab.Book)
                .Select(a => new AuthorDTO
                {
                    AuthorId = a.AuthorId,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Nationality = a.Nationality,
                    Description = a.Description,
                    ProfileImage = a.ProfileImage,
                    Books = a.AuthorBooks
                        .Where(ab => ab.Role == AuthorRole.Author)
                        .Select(ab => new BookDTO
                        {
                            ISBN = ab.Book.ISBN,
                            Title = ab.Book.Title,
                            Genre = ab.Book.Genre,
                            IsAdapted = ab.Book.IsAdapted,
                            FilmTitle = ab.Book.FilmTitle,
                            CoverImage = ab.Book.CoverImage,
                            Description = ab.Book.Description
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return author;
        }

        public async Task<AuthorDTO> CreateAuthorAsync(CreateAuthorDTO createAuthorDto)
        {
            return await CreateAuthorAsync(createAuthorDto, saveChanges: true);
        }

        public async Task<AuthorDTO> CreateAuthorAsync(CreateAuthorDTO createAuthorDto, bool saveChanges = true)
        {
            string? profileImageUrl = null;
            
            // Handle image upload to Cloudinary
            if (createAuthorDto.ProfileImage != null)
            {
                try
                {
                    profileImageUrl = await _cloudinaryService.UploadImageAsync(createAuthorDto.ProfileImage);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to upload image: {ex.Message}");
                }
            }

            var author = new Author
            {
                FirstName = createAuthorDto.FirstName,
                LastName = createAuthorDto.LastName,
                Nationality = createAuthorDto.Nationality,
                Description = createAuthorDto.Description,
                ProfileImage = profileImageUrl
            };

            _context.Authors.Add(author);
            
            if (saveChanges)
            {
                await _context.SaveChangesAsync();
            }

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

        public async Task<AuthorDTO?> UpdateAuthorAsync(int id, UpdateAuthorDTO updateAuthorDto)
        {
            try
            {
                Console.WriteLine($"Updating author with ID: {id}");
                Console.WriteLine($"New data - FirstName: {updateAuthorDto.FirstName}, LastName: {updateAuthorDto.LastName}");
                
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    Console.WriteLine($"Author with ID {id} not found");
                    return null;
                }
                
                Console.WriteLine($"Found author - Current FirstName: {author.FirstName}, LastName: {author.LastName}");

                // Handle image operations
                if (updateAuthorDto.RemoveImage)
                {
                    // User wants to remove the image completely
                    if (!string.IsNullOrEmpty(author.ProfileImage))
                    {
                        try
                        {
                            var oldPublicId = _cloudinaryService.ExtractPublicIdFromUrl(author.ProfileImage);
                            Console.WriteLine($"Removing image with public ID: {oldPublicId}");
                            var deleteResult = await _cloudinaryService.DeleteImageAsync(oldPublicId);
                            Console.WriteLine($"Image removal result: {deleteResult}");
                        }
                        catch (Exception deleteEx)
                        {
                            Console.WriteLine($"Warning: Failed to delete image: {deleteEx.Message}");
                        }
                    }
                    author.ProfileImage = null;
                    Console.WriteLine("Image removed from author profile");
                }
                else if (updateAuthorDto.ProfileImage != null && updateAuthorDto.ProfileImage.Length > 0)
                {
                    // User wants to upload a new image
                    try
                    {
                        Console.WriteLine($"Processing new image: {updateAuthorDto.ProfileImage.FileName}");
                        
                        // Delete old image FIRST if exists
                        if (!string.IsNullOrEmpty(author.ProfileImage))
                        {
                            try
                            {
                                var oldPublicId = _cloudinaryService.ExtractPublicIdFromUrl(author.ProfileImage);
                                Console.WriteLine($"Deleting old image with public ID: {oldPublicId}");
                                var deleteResult = await _cloudinaryService.DeleteImageAsync(oldPublicId);
                                Console.WriteLine($"Old image deletion result: {deleteResult}");
                            }
                            catch (Exception deleteEx)
                            {
                                Console.WriteLine($"Warning: Failed to delete old image: {deleteEx.Message}");
                                // Continue with upload even if deletion fails
                            }
                        }
                        
                        // Upload new image
                        var newImageUrl = await _cloudinaryService.UploadImageAsync(updateAuthorDto.ProfileImage);
                        author.ProfileImage = newImageUrl;
                        Console.WriteLine($"Updated image URL: {newImageUrl}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error uploading image: {ex.Message}");
                        throw new InvalidOperationException($"Failed to upload image: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("No image changes requested, keeping existing image");
                }

                // Update author properties
                author.FirstName = updateAuthorDto.FirstName;
                author.LastName = updateAuthorDto.LastName;
                author.Nationality = updateAuthorDto.Nationality;
                author.Description = updateAuthorDto.Description;

                // Mark entity as modified to ensure EF tracks changes
                _context.Authors.Update(author);
                
                // Save changes to database
                Console.WriteLine($"Saving changes to database...");
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChanges result: {result} rows affected");
                
                if (result > 0)
                {
                    Console.WriteLine($"Successfully updated author - New FirstName: {author.FirstName}, LastName: {author.LastName}");
                    // Return updated author data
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
                else
                {
                    Console.WriteLine("No changes were saved to the database");
                    throw new InvalidOperationException("No changes were saved to the database");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to update author: {ex.Message}");
            }
        }

        public async Task<AuthorDTO?> UpdateAuthorImageAsync(int id, IFormFile profileImage)
        {
            try
            {
                Console.WriteLine($"Updating image for author with ID: {id}");
                
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                {
                    Console.WriteLine($"Author with ID {id} not found");
                    return null;
                }

                // Handle image upload to Cloudinary
                if (profileImage != null)
                {
                    try
                    {
                        var newImageUrl = await _cloudinaryService.UploadImageAsync(profileImage);
                        
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(author.ProfileImage))
                        {
                            var oldPublicId = _cloudinaryService.ExtractPublicIdFromUrl(author.ProfileImage);
                            await _cloudinaryService.DeleteImageAsync(oldPublicId);
                        }
                        
                        author.ProfileImage = newImageUrl;
                        Console.WriteLine($"Updated image URL: {newImageUrl}");
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Failed to upload image: {ex.Message}");
                    }
                }

                // Mark entity as modified to ensure EF tracks changes
                _context.Authors.Update(author);
                
                // Save changes to database
                Console.WriteLine($"Saving image changes to database...");
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChanges result: {result} rows affected");
                
                if (result > 0)
                {
                    Console.WriteLine($"Successfully updated author image");
                    // Return updated author data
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
                else
                {
                    Console.WriteLine("No changes were saved to the database");
                    throw new InvalidOperationException("No changes were saved to the database");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to update author image: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
                return false;

            // Delete profile image from Cloudinary if exists
            if (!string.IsNullOrEmpty(author.ProfileImage))
            {
                try
                {
                    var publicId = _cloudinaryService.ExtractPublicIdFromUrl(author.ProfileImage);
                    Console.WriteLine($"Deleting author profile image with public ID: {publicId}");
                    var deleteResult = await _cloudinaryService.DeleteImageAsync(publicId);
                    Console.WriteLine($"Author profile image deletion result: {deleteResult}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Failed to delete author profile image: {ex.Message}");
                }
            }

            // Find all books where this author is the main author
            var mainAuthorBooks = await _context.AuthorBooks
                .Where(ab => ab.AuthorId == id && ab.Role == AuthorRole.Author)
                .Select(ab => ab.ISBN)
                .ToListAsync();

            // Delete all books where this author is the main author
            // Note: We need to use BookService to properly clean up cover images from Cloudinary
            // For now, we'll handle the book deletion manually but we should consider refactoring
            // to use BookService.DeleteBookAsync for each book
            foreach (var isbn in mainAuthorBooks)
            {
                var book = await _context.Books.FindAsync(isbn);
                if (book != null)
                {
                    // Delete cover image from Cloudinary if exists
                    if (!string.IsNullOrEmpty(book.CoverImage))
                    {
                        try
                        {
                            var publicId = _cloudinaryService.ExtractPublicIdFromUrl(book.CoverImage);
                            Console.WriteLine($"Deleting book cover image with public ID: {publicId}");
                            var deleteResult = await _cloudinaryService.DeleteImageAsync(publicId);
                            Console.WriteLine($"Book cover image deletion result: {deleteResult}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Warning: Failed to delete book cover image: {ex.Message}");
                        }
                    }

                    // Remove all author relationships for this book
                    var authorBooks = _context.AuthorBooks.Where(ab => ab.ISBN == isbn);
                    _context.AuthorBooks.RemoveRange(authorBooks);
                    
                    // Remove the book itself
                    _context.Books.Remove(book);
                }
            }

            // Remove all co-author relationships for this author
            var coAuthorRelations = _context.AuthorBooks.Where(ab => ab.AuthorId == id && ab.Role == AuthorRole.CoAuthor);
            _context.AuthorBooks.RemoveRange(coAuthorRelations);

            // Finally, remove the author
            _context.Authors.Remove(author);
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AuthorDTO>> SearchAuthorsAsync(string searchTerm)
        {
            var authors = await _context.Authors
                .Where(a => a.FirstName.Contains(searchTerm) || 
                           a.LastName.Contains(searchTerm) || 
                           a.Nationality.Contains(searchTerm))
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

        public async Task<IEnumerable<AuthorDTO>> GetAuthorsByNationalityAsync(string nationality)
        {
            var authors = await _context.Authors
                .Where(a => a.Nationality == nationality)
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
    }
}

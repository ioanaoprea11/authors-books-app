using AuthorsBooksApp.API.DTOs;

namespace AuthorsBooksApp.API.Services
{
    public interface IBookService
    {
        Task<BookDTO?> CreateBookAsync(CreateBookDTO createBookDto);
        Task<BookDTO?> GetBookByIsbnAsync(string isbn);
        Task<List<BookDTO>> GetAllBooksAsync();
        Task<BookDTO?> UpdateBookAsync(string isbn, UpdateBookDTO updateBookDto);
        Task<bool> DeleteBookAsync(string isbn);
        Task<List<AuthorDTO>> SearchAuthorsAsync(string searchTerm);
        Task<AuthorDTO?> GetAuthorByIdAsync(int authorId);
    }
}




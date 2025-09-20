using AuthorsBooksApp.API.DTOs;
using Microsoft.AspNetCore.Http;

namespace AuthorsBooksApp.API.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDTO>> GetAllAuthorsAsync();
        Task<AuthorDTO?> GetAuthorByIdAsync(int id);
        Task<AuthorDTO> CreateAuthorAsync(CreateAuthorDTO createAuthorDto);
        Task<AuthorDTO?> UpdateAuthorAsync(int id, UpdateAuthorDTO updateAuthorDto);
        Task<AuthorDTO?> UpdateAuthorImageAsync(int id, IFormFile profileImage);
        Task<bool> DeleteAuthorAsync(int id);
        Task<IEnumerable<AuthorDTO>> SearchAuthorsAsync(string searchTerm);
        Task<IEnumerable<AuthorDTO>> GetAuthorsByNationalityAsync(string nationality);
    }
}

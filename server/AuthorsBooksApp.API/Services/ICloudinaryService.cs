using Microsoft.AspNetCore.Http;

namespace AuthorsBooksApp.API.Services
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file);
        Task<string> UploadVideoAsync(IFormFile file);
        Task<bool> DeleteImageAsync(string publicId);
        Task<bool> DeleteVideoAsync(string publicId);
        string ExtractPublicIdFromUrl(string url);
    }
}




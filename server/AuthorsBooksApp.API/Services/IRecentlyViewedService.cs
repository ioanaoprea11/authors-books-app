using AuthorsBooksApp.API.Models;

namespace AuthorsBooksApp.API.Services
{
    public interface IRecentlyViewedService
    {
        Task TrackAuthorViewAsync(int userId, int authorId);
        Task TrackBookViewAsync(int userId, string isbn);
        Task<IEnumerable<Author>> GetRecentlyViewedAuthorsAsync(int userId, int count = 4);
        Task<IEnumerable<Book>> GetRecentlyViewedBooksAsync(int userId, int count = 4);
    }
}

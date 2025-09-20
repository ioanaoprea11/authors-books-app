using AuthorsBooksApp.API.Data;
using AuthorsBooksApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthorsBooksApp.API.Services
{
    public class RecentlyViewedService : IRecentlyViewedService
    {
        private readonly AppDbContext _context;

        public RecentlyViewedService(AppDbContext context)
        {
            _context = context;
        }

        public async Task TrackAuthorViewAsync(int userId, int authorId)
        {
            try
            {
                Console.WriteLine($"Starting author view tracking: User {userId}, Author {authorId}");
                
                // Use a transaction to prevent race conditions
                using var transaction = await _context.Database.BeginTransactionAsync();
                
                try
                {
                    // Check if this author was already viewed by this user
                    var existingView = await _context.RecentlyViewedAuthors
                        .FirstOrDefaultAsync(rva => rva.UserId == userId && rva.AuthorId == authorId);

                    if (existingView != null)
                    {
                        // Update the existing view timestamp
                        existingView.ViewedAt = DateTime.UtcNow;
                        Console.WriteLine($"Updated existing author view: User {userId}, Author {authorId}");
                    }
                    else
                    {
                        // Add new view
                        var newView = new RecentlyViewedAuthors
                        {
                            UserId = userId,
                            AuthorId = authorId,
                            ViewedAt = DateTime.UtcNow
                        };
                        _context.RecentlyViewedAuthors.Add(newView);
                        Console.WriteLine($"Added new author view: User {userId}, Author {authorId}");
                    }

                    // Ensure we only keep the 4 most recent views for this user
                    await MaintainMaxViewsAsync(userId, isAuthor: true);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    Console.WriteLine($"Successfully tracked author view: User {userId}, Author {authorId}");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    Console.WriteLine($"Transaction rolled back for author view: {ex.Message}");
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error tracking author view: {ex.Message}");
            }
        }

        public async Task TrackBookViewAsync(int userId, string isbn)
        {
            try
            {
                Console.WriteLine($"Starting book view tracking: User {userId}, Book {isbn}");
                
                // Use a transaction to prevent race conditions
                using var transaction = await _context.Database.BeginTransactionAsync();
                
                try
                {
                    // Check if this book was already viewed by this user
                    var existingView = await _context.RecentlyViewedBooks
                        .FirstOrDefaultAsync(rvb => rvb.UserId == userId && rvb.ISBN == isbn);

                    if (existingView != null)
                    {
                        // Update the existing view timestamp
                        existingView.ViewedAt = DateTime.UtcNow;
                        Console.WriteLine($"Updated existing book view: User {userId}, Book {isbn}");
                    }
                    else
                    {
                        // Add new view
                        var newView = new RecentlyViewedBooks
                        {
                            UserId = userId,
                            ISBN = isbn,
                            ViewedAt = DateTime.UtcNow
                        };
                        _context.RecentlyViewedBooks.Add(newView);
                        Console.WriteLine($"Added new book view: User {userId}, Book {isbn}");
                    }

                    // Ensure we only keep the 4 most recent views for this user
                    await MaintainMaxViewsAsync(userId, isAuthor: false);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    Console.WriteLine($"Successfully tracked book view: User {userId}, Book {isbn}");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    Console.WriteLine($"Transaction rolled back for book view: {ex.Message}");
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error tracking book view: {ex.Message}");
            }
        }

        public async Task<IEnumerable<Author>> GetRecentlyViewedAuthorsAsync(int userId, int count = 4)
        {
            try
            {
                var recentlyViewed = await _context.RecentlyViewedAuthors
                    .Where(rva => rva.UserId == userId)
                    .OrderByDescending(rva => rva.ViewedAt)
                    .Take(count)
                    .Include(rva => rva.Author)
                    .Select(rva => rva.Author)
                    .ToListAsync();

                return recentlyViewed;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting recently viewed authors: {ex.Message}");
                return new List<Author>();
            }
        }

        public async Task<IEnumerable<Book>> GetRecentlyViewedBooksAsync(int userId, int count = 4)
        {
            try
            {
                var recentlyViewed = await _context.RecentlyViewedBooks
                    .Where(rvb => rvb.UserId == userId)
                    .OrderByDescending(rvb => rvb.ViewedAt)
                    .Take(count)
                    .Include(rvb => rvb.Book)
                        .ThenInclude(b => b.AuthorBooks)
                            .ThenInclude(ab => ab.Author)
                    .Select(rvb => rvb.Book)
                    .ToListAsync();

                return recentlyViewed;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting recently viewed books: {ex.Message}");
                return new List<Book>();
            }
        }

        private async Task MaintainMaxViewsAsync(int userId, bool isAuthor)
        {
            try
            {
                if (isAuthor)
                {
                    // Get all author views for this user, ordered by most recent
                    var allViews = await _context.RecentlyViewedAuthors
                        .Where(rva => rva.UserId == userId)
                        .OrderByDescending(rva => rva.ViewedAt)
                        .ToListAsync();

                    // If we have more than 4, remove the oldest ones
                    if (allViews.Count > 4)
                    {
                        var viewsToRemove = allViews.Skip(4).ToList();
                        _context.RecentlyViewedAuthors.RemoveRange(viewsToRemove);
                    }
                }
                else
                {
                    // Get all book views for this user, ordered by most recent
                    var allViews = await _context.RecentlyViewedBooks
                        .Where(rvb => rvb.UserId == userId)
                        .OrderByDescending(rvb => rvb.ViewedAt)
                        .ToListAsync();

                    // If we have more than 4, remove the oldest ones
                    if (allViews.Count > 4)
                    {
                        var viewsToRemove = allViews.Skip(4).ToList();
                        _context.RecentlyViewedBooks.RemoveRange(viewsToRemove);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error maintaining max views: {ex.Message}");
            }
        }
    }
}

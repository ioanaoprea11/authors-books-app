using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Models;

namespace AuthorsBooksApp.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Tabels
        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<AuthorBook> AuthorBooks { get; set; }
        public DbSet<Nationality> Nationalities { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<RecentlyViewedAuthors> RecentlyViewedAuthors { get; set; }
        public DbSet<RecentlyViewedBooks> RecentlyViewedBooks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Many-to-many relation
            modelBuilder.Entity<AuthorBook>()
                .HasKey(ab => ab.Id);
            
            modelBuilder.Entity<AuthorBook>()
                .Property(ab => ab.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<AuthorBook>()
                .HasOne(ab => ab.Author)
                .WithMany(a => a.AuthorBooks)
                .HasForeignKey(ab => ab.AuthorId);

            modelBuilder.Entity<AuthorBook>()
                .HasOne(ab => ab.Book)
                .WithMany(b => b.AuthorBooks)
                .HasForeignKey(ab => ab.ISBN);

            // Configurarea cheii primare pentru Book (ISBN)
            modelBuilder.Entity<Book>()
                .HasKey(b => b.ISBN);

            // Configurarea cheii primare pentru Nationality
            modelBuilder.Entity<Nationality>()
                .HasKey(n => n.Code);

            // Configurarea cheii primare pentru Genre
            modelBuilder.Entity<Genre>()
                .HasKey(g => g.Code);

            // Configurarea relației User-Logs (SetNull to preserve logs)
            modelBuilder.Entity<Log>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configurarea relației User -> RecentlyViewedAuthors
            modelBuilder.Entity<RecentlyViewedAuthors>()
                .HasOne(rva => rva.User)
                .WithMany()
                .HasForeignKey(rva => rva.UserId);

            modelBuilder.Entity<RecentlyViewedAuthors>()
                .HasOne(rva => rva.Author)
                .WithMany()
                .HasForeignKey(rva => rva.AuthorId);

            // Configurarea relației User -> RecentlyViewedBooks
            modelBuilder.Entity<RecentlyViewedBooks>()
                .HasOne(rvb => rvb.User)
                .WithMany()
                .HasForeignKey(rvb => rvb.UserId);

            modelBuilder.Entity<RecentlyViewedBooks>()
                .HasOne(rvb => rvb.Book)
                .WithMany()
                .HasForeignKey(rvb => rvb.ISBN);
        }
    }
}

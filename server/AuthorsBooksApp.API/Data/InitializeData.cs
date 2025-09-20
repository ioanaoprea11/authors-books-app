using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.API.Models;
using BCrypt.Net;

namespace AuthorsBooksApp.API.Data
{
    public static class InitializeData
    {
        public static async Task SeedDataAsync(AppDbContext context)
        {
            // Genres (exact datele din poza ta)
            if (!await context.Genres.AnyAsync())
            {
                var genres = new[]
                {
                    new Genre { Code = "FIC", Name = "Fiction" },
                    new Genre { Code = "ROM", Name = "Romance" },
                    new Genre { Code = "THR", Name = "Thriller" },
                    new Genre { Code = "MYS", Name = "Mystery" },
                    new Genre { Code = "SFI", Name = "Science Fiction" },
                    new Genre { Code = "FAN", Name = "Fantasy" },
                    new Genre { Code = "HOR", Name = "Horror" },
                    new Genre { Code = "BIO", Name = "Biography" },
                    new Genre { Code = "HIS", Name = "History" },
                    new Genre { Code = "PHI", Name = "Philosophy" },
                    new Genre { Code = "POE", Name = "Poetry" },
                    new Genre { Code = "CHI", Name = "Children's Literature" },
                    new Genre { Code = "YAD", Name = "Young Adult" },
                    new Genre { Code = "COM", Name = "Comedy" },
                    new Genre { Code = "DRA", Name = "Drama" },
                    new Genre { Code = "ADV", Name = "Adventure" }
                };
                context.Genres.AddRange(genres);
            }

            // Nationalities (exact datele din poza ta)
            if (!await context.Nationalities.AnyAsync())
            {
                var nationalities = new[]
                {
                    new Nationality { Code = "000", Name = "American" },
                    new Nationality { Code = "111", Name = "British" },
                    new Nationality { Code = "600", Name = "French" },
                    new Nationality { Code = "601", Name = "German" },
                    new Nationality { Code = "602", Name = "Italian" },
                    new Nationality { Code = "603", Name = "Spanish" },
                    new Nationality { Code = "604", Name = "Russian" },
                    new Nationality { Code = "605", Name = "Japanese" },
                    new Nationality { Code = "606", Name = "Chinese" },
                    new Nationality { Code = "607", Name = "Indian" },
                    new Nationality { Code = "950", Name = "Brazilian" },
                    new Nationality { Code = "951", Name = "Canadian" },
                    new Nationality { Code = "952", Name = "Australian" },
                    new Nationality { Code = "953", Name = "Mexican" },
                    new Nationality { Code = "954", Name = "Irish" },
                    new Nationality { Code = "955", Name = "Portuguese" },
                    new Nationality { Code = "956", Name = "Greek" },
                    new Nationality { Code = "957", Name = "Turkish" },
                    new Nationality { Code = "958", Name = "Polish" },
                    new Nationality { Code = "959", Name = "Czech" },
                    new Nationality { Code = "960", Name = "Hungarian" },
                    new Nationality { Code = "961", Name = "Romanian" }
                };
                context.Nationalities.AddRange(nationalities);
            }

            await context.SaveChangesAsync();

            // Users (22 înregistrări)
            if (!await context.Users.AnyAsync())
            {
                var users = new[]
                {
                    new User { UserId = 1, FirstName = "Admin", LastName = "User", Email = "admin@authorsbooks.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Admin },
                    new User { UserId = 2, FirstName = "Auditor", LastName = "User", Email = "auditor@authorsbooks.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Auditor },
                    new User { UserId = 3, FirstName = "John", LastName = "Smith", Email = "john.smith@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 4, FirstName = "Jane", LastName = "Doe", Email = "jane.doe@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 5, FirstName = "Michael", LastName = "Johnson", Email = "michael.johnson@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 6, FirstName = "Sarah", LastName = "Williams", Email = "sarah.williams@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 7, FirstName = "David", LastName = "Brown", Email = "david.brown@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 8, FirstName = "Emily", LastName = "Davis", Email = "emily.davis@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 9, FirstName = "Robert", LastName = "Miller", Email = "robert.miller@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 10, FirstName = "Lisa", LastName = "Wilson", Email = "lisa.wilson@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 11, FirstName = "James", LastName = "Moore", Email = "james.moore@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 12, FirstName = "Maria", LastName = "Taylor", Email = "maria.taylor@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 13, FirstName = "William", LastName = "Anderson", Email = "william.anderson@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 14, FirstName = "Jennifer", LastName = "Thomas", Email = "jennifer.thomas@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 15, FirstName = "Christopher", LastName = "Jackson", Email = "christopher.jackson@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 16, FirstName = "Amanda", LastName = "White", Email = "amanda.white@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 17, FirstName = "Daniel", LastName = "Harris", Email = "daniel.harris@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 18, FirstName = "Jessica", LastName = "Martin", Email = "jessica.martin@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 19, FirstName = "Matthew", LastName = "Garcia", Email = "matthew.garcia@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 20, FirstName = "Ashley", LastName = "Martinez", Email = "ashley.martinez@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 21, FirstName = "Andrew", LastName = "Robinson", Email = "andrew.robinson@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic },
                    new User { UserId = 22, FirstName = "Stephanie", LastName = "Clark", Email = "stephanie.clark@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), Role = UserRole.Basic }
                };
                context.Users.AddRange(users);
            }

            // Authors (25 înregistrări - internaționali + români)
            if (!await context.Authors.AnyAsync())
            {
                var authors = new[]
                {
                    // Autori internaționali
                    new Author { AuthorId = 1, FirstName = "William", LastName = "Shakespeare", Nationality = "British", Description = "English playwright and poet, widely regarded as the greatest writer in the English language." },
                    new Author { AuthorId = 2, FirstName = "Charles", LastName = "Dickens", Nationality = "British", Description = "English writer and social critic who created some of the world's best-known fictional characters." },
                    new Author { AuthorId = 3, FirstName = "Mark", LastName = "Twain", Nationality = "American", Description = "American writer, humorist, entrepreneur, publisher, and lecturer." },
                    new Author { AuthorId = 4, FirstName = "Jane", LastName = "Austen", Nationality = "British", Description = "English novelist known primarily for her six major novels, which interpret, critique and comment upon the British landed gentry." },
                    new Author { AuthorId = 5, FirstName = "Ernest", LastName = "Hemingway", Nationality = "American", Description = "American novelist, short-story writer, and journalist. His economical and understated style had a strong influence on 20th-century fiction." },
                    new Author { AuthorId = 6, FirstName = "Fyodor", LastName = "Dostoevsky", Nationality = "Russian", Description = "Russian novelist, short story writer, essayist, and journalist. His works explore human psychology in the troubled political, social, and spiritual atmosphere of 19th-century Russia." },
                    new Author { AuthorId = 7, FirstName = "Leo", LastName = "Tolstoy", Nationality = "Russian", Description = "Russian writer who is regarded as one of the greatest authors of all time. He received nominations for the Nobel Prize in Literature every year from 1902 to 1906." },
                    new Author { AuthorId = 8, FirstName = "George", LastName = "Orwell", Nationality = "British", Description = "English novelist, essayist, journalist, and critic. His work is characterised by lucid prose, biting social criticism, opposition to totalitarianism, and outspoken support of democratic socialism." },
                    new Author { AuthorId = 9, FirstName = "J.R.R.", LastName = "Tolkien", Nationality = "British", Description = "English writer, poet, philologist, and academic, best known as the author of the high fantasy works The Hobbit and The Lord of the Rings." },
                    new Author { AuthorId = 10, FirstName = "Agatha", LastName = "Christie", Nationality = "British", Description = "English writer known for her 66 detective novels and 14 short story collections, particularly those revolving around fictional detectives Hercule Poirot and Miss Marple." },
                    new Author { AuthorId = 11, FirstName = "Isaac", LastName = "Asimov", Nationality = "American", Description = "American writer and professor of biochemistry at Boston University. He was known for his works of science fiction and popular science." },
                    new Author { AuthorId = 12, FirstName = "Ray", LastName = "Bradbury", Nationality = "American", Description = "American author and screenwriter. One of the most celebrated 20th-century American writers." },
                    new Author { AuthorId = 13, FirstName = "Harper", LastName = "Lee", Nationality = "American", Description = "American novelist best known for her 1960 novel To Kill a Mockingbird." },
                    new Author { AuthorId = 14, FirstName = "Gabriel", LastName = "García Márquez", Nationality = "Colombian", Description = "Colombian novelist, short-story writer, screenwriter, and journalist, known affectionately as Gabo or Gabito throughout Latin America." },
                    new Author { AuthorId = 15, FirstName = "Milan", LastName = "Kundera", Nationality = "Czech", Description = "Czech-born French writer who went into exile in France in 1975, becoming a naturalised French citizen in 1981." },

                    // Autori români
                    new Author { AuthorId = 16, FirstName = "Mihai", LastName = "Eminescu", Nationality = "Romanian", Description = "Romanian poet, novelist, and journalist, generally regarded as the most famous and influential Romanian poet." },
                    new Author { AuthorId = 17, FirstName = "Ion", LastName = "Creangă", Nationality = "Romanian", Description = "Romanian writer, raconteur and schoolteacher. A main figure in 19th-century Romanian literature." },
                    new Author { AuthorId = 18, FirstName = "Mircea", LastName = "Eliade", Nationality = "Romanian", Description = "Romanian historian of religion, fiction writer, philosopher, and professor at the University of Chicago." },
                    new Author { AuthorId = 19, FirstName = "Eugen", LastName = "Ionesco", Nationality = "Romanian", Description = "Romanian-French playwright who wrote mostly in French, and one of the foremost figures of the French Avant-garde theatre." },
                    new Author { AuthorId = 20, FirstName = "Liviu", LastName = "Rebreanu", Nationality = "Romanian", Description = "Romanian novelist, playwright, short story writer, and journalist." },
                    new Author { AuthorId = 21, FirstName = "Camil", LastName = "Petrescu", Nationality = "Romanian", Description = "Romanian playwright, novelist, philosopher, poet, and literary theorist." },
                    new Author { AuthorId = 22, FirstName = "George", LastName = "Călinescu", Nationality = "Romanian", Description = "Romanian literary critic, historian, novelist, academician and journalist, one of the most important Romanian literary figures of the 20th century." },
                    new Author { AuthorId = 23, FirstName = "Lucian", LastName = "Blaga", Nationality = "Romanian", Description = "Romanian philosopher, poet, playwright, and novelist." },
                    new Author { AuthorId = 24, FirstName = "Marin", LastName = "Preda", Nationality = "Romanian", Description = "Romanian novelist, one of the most important Romanian writers of the second half of the 20th century." },
                    new Author { AuthorId = 25, FirstName = "Nicolae", LastName = "Labiș", Nationality = "Romanian", Description = "Romanian poet, one of the most important voices of the 1960s generation." }
                };
                context.Authors.AddRange(authors);
            }

            // Books (25 înregistrări - internaționale + românești)
            if (!await context.Books.AnyAsync())
            {
                var books = new[]
                {
                    // Cărți internaționale (ISBN-uri cu coduri de țară corecte)
                    new Book { ISBN = "978-111-123456-7", Title = "Romeo and Juliet", Genre = "DRA", IsAdapted = true, FilmTitle = "Romeo and Juliet (1968)", Description = "A tragedy written by William Shakespeare early in his career about two young star-crossed lovers whose deaths ultimately unite their feuding families." },
                    new Book { ISBN = "978-111-123457-4", Title = "Great Expectations", Genre = "FIC", IsAdapted = true, FilmTitle = "Great Expectations (1946)", Description = "A novel by Charles Dickens that depicts the personal growth and personal development of an orphan nicknamed Pip." },
                    new Book { ISBN = "978-000-123458-1", Title = "The Adventures of Tom Sawyer", Genre = "ADV", IsAdapted = true, FilmTitle = "Tom Sawyer (1973)", Description = "A novel by Mark Twain about a young boy growing up along the Mississippi River." },
                    new Book { ISBN = "978-111-123459-8", Title = "Pride and Prejudice", Genre = "ROM", IsAdapted = true, FilmTitle = "Pride and Prejudice (2005)", Description = "A romantic novel by Jane Austen that follows the character development of Elizabeth Bennet." },
                    new Book { ISBN = "978-000-123460-4", Title = "The Old Man and the Sea", Genre = "FIC", IsAdapted = true, FilmTitle = "The Old Man and the Sea (1958)", Description = "A short novel by Ernest Hemingway about an aging Cuban fisherman who struggles with a giant marlin." },
                    new Book { ISBN = "978-604-123461-1", Title = "Crime and Punishment", Genre = "THR", IsAdapted = true, FilmTitle = "Crime and Punishment (1970)", Description = "A novel by Fyodor Dostoevsky about the mental anguish and moral dilemmas of an impoverished ex-student in Saint Petersburg." },
                    new Book { ISBN = "978-604-123462-8", Title = "War and Peace", Genre = "HIS", IsAdapted = true, FilmTitle = "War and Peace (1956)", Description = "A novel by Leo Tolstoy that chronicles the French invasion of Russia and the impact of the Napoleonic era on Tsarist society." },
                    new Book { ISBN = "978-111-123463-5", Title = "1984", Genre = "SFI", IsAdapted = true, FilmTitle = "1984 (1984)", Description = "A dystopian social science fiction novel by George Orwell about totalitarian control and surveillance." },
                    new Book { ISBN = "978-111-123464-2", Title = "The Hobbit", Genre = "FAN", IsAdapted = true, FilmTitle = "The Hobbit (2012)", Description = "A fantasy novel by J.R.R. Tolkien about the quest of home-loving hobbit Bilbo Baggins." },
                    new Book { ISBN = "978-111-123465-9", Title = "Murder on the Orient Express", Genre = "MYS", IsAdapted = true, FilmTitle = "Murder on the Orient Express (1974)", Description = "A detective novel by Agatha Christie featuring the Belgian detective Hercule Poirot." },
                    new Book { ISBN = "978-000-123466-6", Title = "Foundation", Genre = "SFI", IsAdapted = false, Description = "A science fiction novel by Isaac Asimov about psychohistory, a mathematical way of predicting the future." },
                    new Book { ISBN = "978-000-123467-3", Title = "Fahrenheit 451", Genre = "SFI", IsAdapted = true, FilmTitle = "Fahrenheit 451 (1966)", Description = "A dystopian novel by Ray Bradbury about a future American society where books are outlawed." },
                    new Book { ISBN = "978-000-123468-0", Title = "To Kill a Mockingbird", Genre = "FIC", IsAdapted = true, FilmTitle = "To Kill a Mockingbird (1962)", Description = "A novel by Harper Lee about the serious issues of rape and racial inequality." },
                    new Book { ISBN = "978-950-123469-7", Title = "One Hundred Years of Solitude", Genre = "FIC", IsAdapted = false, Description = "A novel by Gabriel García Márquez that tells the multi-generational story of the Buendía family." },
                    new Book { ISBN = "978-959-123470-3", Title = "The Unbearable Lightness of Being", Genre = "FIC", IsAdapted = true, FilmTitle = "The Unbearable Lightness of Being (1988)", Description = "A novel by Milan Kundera about a young woman in love with a man torn between his love for her and his incorrigible womanizing." },

                    // Cărți românești (ISBN-uri cu codul 961 pentru România)
                    new Book { ISBN = "978-961-123471-0", Title = "Luceafărul", Genre = "POE", IsAdapted = false, Description = "Poemul epic al lui Mihai Eminescu, considerat capodopera poeziei românești." },
                    new Book { ISBN = "978-961-123472-7", Title = "Amintiri din copilărie", Genre = "BIO", IsAdapted = false, Description = "Memoriile lui Ion Creangă despre copilăria sa în satul Humulești." },
                    new Book { ISBN = "978-961-123473-4", Title = "Maitreyi", Genre = "FIC", IsAdapted = false, Description = "Romanul lui Mircea Eliade despre dragostea imposibilă între un inginer român și o tânără bengaleză." },
                    new Book { ISBN = "978-961-123474-1", Title = "Rhinocéros", Genre = "DRA", IsAdapted = true, FilmTitle = "Rhinocéros (1974)", Description = "Piesa de teatru a lui Eugen Ionesco despre conformism și pierderea identității umane." },
                    new Book { ISBN = "978-961-123475-8", Title = "Ion", Genre = "FIC", IsAdapted = true, FilmTitle = "Ion (1982)", Description = "Romanul lui Liviu Rebreanu despre lupta pentru pământ a țăranului român." },
                    new Book { ISBN = "978-961-123476-5", Title = "Patul lui Procust", Genre = "FIC", IsAdapted = false, Description = "Romanul lui Camil Petrescu despre relațiile umane complexe și iubirea." },
                    new Book { ISBN = "978-961-123477-2", Title = "Enigma Otiliei", Genre = "FIC", IsAdapted = false, Description = "Romanul lui George Călinescu despre viața intelectuală bucureșteană din perioada interbelică." },
                    new Book { ISBN = "978-961-123478-9", Title = "Poezii", Genre = "POE", IsAdapted = false, Description = "Poezii de Lucian Blaga, unul dintre cei mai importanți poeți români." },
                    new Book { ISBN = "978-961-123479-6", Title = "Moromeții", Genre = "FIC", IsAdapted = true, FilmTitle = "Moromeții (1987)", Description = "Romanul lui Marin Preda despre viața țăranilor români în perioada interbelică." },
                    new Book { ISBN = "978-961-123480-2", Title = "Cântecul păsărilor", Genre = "POE", IsAdapted = false, Description = "Poezii de Nicolae Labiș, reprezentant al generației 60." }
                };
                context.Books.AddRange(books);
            }

            await context.SaveChangesAsync();

            // AuthorBook (legături între autori și cărți)
            if (!await context.AuthorBooks.AnyAsync())
            {
                var authorBooks = new[]
                {
                    // Cărți internaționale
                    new AuthorBook { AuthorId = 1, ISBN = "978-111-123456-7", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 2, ISBN = "978-111-123457-4", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 3, ISBN = "978-000-123458-1", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 4, ISBN = "978-111-123459-8", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 5, ISBN = "978-000-123460-4", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 6, ISBN = "978-604-123461-1", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 7, ISBN = "978-604-123462-8", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 8, ISBN = "978-111-123463-5", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 9, ISBN = "978-111-123464-2", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 10, ISBN = "978-111-123465-9", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 11, ISBN = "978-000-123466-6", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 12, ISBN = "978-000-123467-3", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 13, ISBN = "978-000-123468-0", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 14, ISBN = "978-950-123469-7", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 15, ISBN = "978-959-123470-3", Role = AuthorRole.Author },

                    // Cărți românești
                    new AuthorBook { AuthorId = 16, ISBN = "978-961-123471-0", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 17, ISBN = "978-961-123472-7", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 18, ISBN = "978-961-123473-4", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 19, ISBN = "978-961-123474-1", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 20, ISBN = "978-961-123475-8", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 21, ISBN = "978-961-123476-5", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 22, ISBN = "978-961-123477-2", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 23, ISBN = "978-961-123478-9", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 24, ISBN = "978-961-123479-6", Role = AuthorRole.Author },
                    new AuthorBook { AuthorId = 25, ISBN = "978-961-123480-2", Role = AuthorRole.Author }
                };
                context.AuthorBooks.AddRange(authorBooks);
            }

            await context.SaveChangesAsync();
        }
    }
}

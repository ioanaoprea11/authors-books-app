-- Script de inițializare baza de date AuthorsBooksApp
-- Conține date de test pentru toate tabelele necesare

-- 1. NOMENCLATOARE (Genres și Nationalities)

-- Genres (20 înregistrări)
INSERT OR IGNORE INTO Genres (Code, Name) VALUES
('FIC', 'Fiction'),
('ROM', 'Romance'),
('THR', 'Thriller'),
('MYS', 'Mystery'),
('SFI', 'Science Fiction'),
('FAN', 'Fantasy'),
('HOR', 'Horror'),
('BIO', 'Biography'),
('HIS', 'History'),
('PHI', 'Philosophy'),
('POE', 'Poetry'),
('CHI', 'Children''s Literature'),
('YAD', 'Young Adult'),
('COM', 'Comedy'),
('DRA', 'Drama'),
('ADV', 'Adventure'),
('WES', 'Western'),
('DET', 'Detective'),
('WAR', 'War'),
('REL', 'Religious');

-- Nationalities (12 înregistrări)
INSERT OR IGNORE INTO Nationalities (Code, Name) VALUES
('NO', 'Norwegian'),
('DK', 'Danish'),
('FI', 'Finnish'),
('IS', 'Icelandic'),
('IE', 'Irish'),
('PT', 'Portuguese'),
('GR', 'Greek'),
('TR', 'Turkish'),
('PL', 'Polish'),
('CZ', 'Czech'),
('HU', 'Hungarian'),
('RO', 'Romanian');

-- 2. USERS (20+ înregistrări)
-- Parolele sunt hash-uite cu BCrypt pentru "password123"
INSERT OR IGNORE INTO Users (UserId, FirstName, LastName, Email, PasswordHash, Role, ProfileImage) VALUES
(1, 'Admin', 'User', 'admin@authorsbooks.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 0, NULL),
(2, 'Auditor', 'User', 'auditor@authorsbooks.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 1, NULL),
(3, 'John', 'Smith', 'john.smith@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(4, 'Jane', 'Doe', 'jane.doe@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(5, 'Michael', 'Johnson', 'michael.johnson@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(6, 'Sarah', 'Williams', 'sarah.williams@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(7, 'David', 'Brown', 'david.brown@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(8, 'Emily', 'Davis', 'emily.davis@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(9, 'Robert', 'Miller', 'robert.miller@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(10, 'Lisa', 'Wilson', 'lisa.wilson@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(11, 'James', 'Moore', 'james.moore@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(12, 'Maria', 'Taylor', 'maria.taylor@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(13, 'William', 'Anderson', 'william.anderson@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(14, 'Jennifer', 'Thomas', 'jennifer.thomas@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(15, 'Christopher', 'Jackson', 'christopher.jackson@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(16, 'Amanda', 'White', 'amanda.white@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(17, 'Daniel', 'Harris', 'daniel.harris@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(18, 'Jessica', 'Martin', 'jessica.martin@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(19, 'Matthew', 'Garcia', 'matthew.garcia@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(20, 'Ashley', 'Martinez', 'ashley.martinez@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(21, 'Andrew', 'Robinson', 'andrew.robinson@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL),
(22, 'Stephanie', 'Clark', 'stephanie.clark@email.com', '$2a$11$rQZ8K9vL2nF5mH8jP3qW0eX7yB4cD6fG9iK2lM5nP8qR1sT4uV7wZ0', 2, NULL);

-- 3. AUTHORS (20+ înregistrări - internaționali + români)
INSERT OR IGNORE INTO Authors (AuthorId, FirstName, LastName, Nationality, Biography, ProfileImage) VALUES
-- Autori internaționali
(1, 'William', 'Shakespeare', 'British', 'English playwright and poet, widely regarded as the greatest writer in the English language.', NULL),
(2, 'Charles', 'Dickens', 'British', 'English writer and social critic who created some of the world''s best-known fictional characters.', NULL),
(3, 'Mark', 'Twain', 'American', 'American writer, humorist, entrepreneur, publisher, and lecturer.', NULL),
(4, 'Jane', 'Austen', 'British', 'English novelist known primarily for her six major novels, which interpret, critique and comment upon the British landed gentry.', NULL),
(5, 'Ernest', 'Hemingway', 'American', 'American novelist, short-story writer, and journalist. His economical and understated style had a strong influence on 20th-century fiction.', NULL),
(6, 'Fyodor', 'Dostoevsky', 'Russian', 'Russian novelist, short story writer, essayist, and journalist. His works explore human psychology in the troubled political, social, and spiritual atmosphere of 19th-century Russia.', NULL),
(7, 'Leo', 'Tolstoy', 'Russian', 'Russian writer who is regarded as one of the greatest authors of all time. He received nominations for the Nobel Prize in Literature every year from 1902 to 1906.', NULL),
(8, 'George', 'Orwell', 'British', 'English novelist, essayist, journalist, and critic. His work is characterised by lucid prose, biting social criticism, opposition to totalitarianism, and outspoken support of democratic socialism.', NULL),
(9, 'J.R.R.', 'Tolkien', 'British', 'English writer, poet, philologist, and academic, best known as the author of the high fantasy works The Hobbit and The Lord of the Rings.', NULL),
(10, 'Agatha', 'Christie', 'British', 'English writer known for her 66 detective novels and 14 short story collections, particularly those revolving around fictional detectives Hercule Poirot and Miss Marple.', NULL),
(11, 'Isaac', 'Asimov', 'American', 'American writer and professor of biochemistry at Boston University. He was known for his works of science fiction and popular science.', NULL),
(12, 'Ray', 'Bradbury', 'American', 'American author and screenwriter. One of the most celebrated 20th-century American writers.', NULL),
(13, 'Harper', 'Lee', 'American', 'American novelist best known for her 1960 novel To Kill a Mockingbird.', NULL),
(14, 'Gabriel', 'García Márquez', 'Colombian', 'Colombian novelist, short-story writer, screenwriter, and journalist, known affectionately as Gabo or Gabito throughout Latin America.', NULL),
(15, 'Milan', 'Kundera', 'Czech', 'Czech-born French writer who went into exile in France in 1975, becoming a naturalised French citizen in 1981.', NULL),

-- Autori români
(16, 'Mihai', 'Eminescu', 'Romanian', 'Romanian poet, novelist, and journalist, generally regarded as the most famous and influential Romanian poet.', NULL),
(17, 'Ion', 'Creangă', 'Romanian', 'Romanian writer, raconteur and schoolteacher. A main figure in 19th-century Romanian literature.', NULL),
(18, 'Mircea', 'Eliade', 'Romanian', 'Romanian historian of religion, fiction writer, philosopher, and professor at the University of Chicago.', NULL),
(19, 'Eugen', 'Ionesco', 'Romanian', 'Romanian-French playwright who wrote mostly in French, and one of the foremost figures of the French Avant-garde theatre.', NULL),
(20, 'Liviu', 'Rebreanu', 'Romanian', 'Romanian novelist, playwright, short story writer, and journalist.', NULL),
(21, 'Camil', 'Petrescu', 'Romanian', 'Romanian playwright, novelist, philosopher, poet, and literary theorist.', NULL),
(22, 'George', 'Călinescu', 'Romanian', 'Romanian literary critic, historian, novelist, academician and journalist, one of the most important Romanian literary figures of the 20th century.', NULL),
(23, 'Lucian', 'Blaga', 'Romanian', 'Romanian philosopher, poet, playwright, and novelist.', NULL),
(24, 'Marin', 'Preda', 'Romanian', 'Romanian novelist, one of the most important Romanian writers of the second half of the 20th century.', NULL),
(25, 'Nicolae', 'Labiș', 'Romanian', 'Romanian poet, one of the most important voices of the 1960s generation.', NULL);

-- 4. BOOKS (20+ înregistrări - internaționale + românești)
INSERT OR IGNORE INTO Books (ISBN, Title, Genre, IsAdapted, FilmTitle, CoverImage, Description) VALUES
-- Cărți internaționale
('978-0-14-143951-8', 'Romeo and Juliet', 'DRA', 1, 'Romeo and Juliet (1968)', NULL, 'A tragedy written by William Shakespeare early in his career about two young star-crossed lovers whose deaths ultimately unite their feuding families.'),
('978-0-14-143956-3', 'Great Expectations', 'FIC', 1, 'Great Expectations (1946)', NULL, 'A novel by Charles Dickens that depicts the personal growth and personal development of an orphan nicknamed Pip.'),
('978-0-14-143956-4', 'The Adventures of Tom Sawyer', 'ADV', 1, 'Tom Sawyer (1973)', NULL, 'A novel by Mark Twain about a young boy growing up along the Mississippi River.'),
('978-0-14-143951-9', 'Pride and Prejudice', 'ROM', 1, 'Pride and Prejudice (2005)', NULL, 'A romantic novel by Jane Austen that follows the character development of Elizabeth Bennet.'),
('978-0-14-143956-5', 'The Old Man and the Sea', 'FIC', 1, 'The Old Man and the Sea (1958)', NULL, 'A short novel by Ernest Hemingway about an aging Cuban fisherman who struggles with a giant marlin.'),
('978-0-14-143956-6', 'Crime and Punishment', 'THR', 1, 'Crime and Punishment (1970)', NULL, 'A novel by Fyodor Dostoevsky about the mental anguish and moral dilemmas of an impoverished ex-student in Saint Petersburg.'),
('978-0-14-143956-7', 'War and Peace', 'HIS', 1, 'War and Peace (1956)', NULL, 'A novel by Leo Tolstoy that chronicles the French invasion of Russia and the impact of the Napoleonic era on Tsarist society.'),
('978-0-14-143956-8', '1984', 'SFI', 1, '1984 (1984)', NULL, 'A dystopian social science fiction novel by George Orwell about totalitarian control and surveillance.'),
('978-0-14-143956-9', 'The Hobbit', 'FAN', 1, 'The Hobbit (2012)', NULL, 'A fantasy novel by J.R.R. Tolkien about the quest of home-loving hobbit Bilbo Baggins.'),
('978-0-14-143957-0', 'Murder on the Orient Express', 'MYS', 1, 'Murder on the Orient Express (1974)', NULL, 'A detective novel by Agatha Christie featuring the Belgian detective Hercule Poirot.'),
('978-0-14-143957-1', 'Foundation', 'SFI', 0, NULL, NULL, 'A science fiction novel by Isaac Asimov about psychohistory, a mathematical way of predicting the future.'),
('978-0-14-143957-2', 'Fahrenheit 451', 'SFI', 1, 'Fahrenheit 451 (1966)', NULL, 'A dystopian novel by Ray Bradbury about a future American society where books are outlawed.'),
('978-0-14-143957-3', 'To Kill a Mockingbird', 'FIC', 1, 'To Kill a Mockingbird (1962)', NULL, 'A novel by Harper Lee about the serious issues of rape and racial inequality.'),
('978-0-14-143957-4', 'One Hundred Years of Solitude', 'FIC', 0, NULL, NULL, 'A novel by Gabriel García Márquez that tells the multi-generational story of the Buendía family.'),
('978-0-14-143957-5', 'The Unbearable Lightness of Being', 'FIC', 1, 'The Unbearable Lightness of Being (1988)', NULL, 'A novel by Milan Kundera about a young woman in love with a man torn between his love for her and his incorrigible womanizing.'),

-- Cărți românești
('978-9-73-123456-7', 'Luceafărul', 'POE', 0, NULL, NULL, 'Poemul epic al lui Mihai Eminescu, considerat capodopera poeziei românești.'),
('978-9-73-123456-8', 'Amintiri din copilărie', 'BIO', 0, NULL, NULL, 'Memoriile lui Ion Creangă despre copilăria sa în satul Humulești.'),
('978-9-73-123456-9', 'Maitreyi', 'FIC', 0, NULL, NULL, 'Romanul lui Mircea Eliade despre dragostea imposibilă între un inginer român și o tânără bengaleză.'),
('978-9-73-123457-0', 'Rhinocéros', 'DRA', 1, 'Rhinocéros (1974)', NULL, 'Piesa de teatru a lui Eugen Ionesco despre conformism și pierderea identității umane.'),
('978-9-73-123457-1', 'Ion', 'FIC', 1, 'Ion (1982)', NULL, 'Romanul lui Liviu Rebreanu despre lupta pentru pământ a țăranului român.'),
('978-9-73-123457-2', 'Patul lui Procust', 'FIC', 0, NULL, NULL, 'Romanul lui Camil Petrescu despre relațiile umane complexe și iubirea.'),
('978-9-73-123457-3', 'Enigma Otiliei', 'FIC', 0, NULL, NULL, 'Romanul lui George Călinescu despre viața intelectuală bucureșteană din perioada interbelică.'),
('978-9-73-123457-4', 'Luceafărul', 'POE', 0, NULL, NULL, 'Poezii de Lucian Blaga, unul dintre cei mai importanți poeți români.'),
('978-9-73-123457-5', 'Moromeții', 'FIC', 1, 'Moromeții (1987)', NULL, 'Romanul lui Marin Preda despre viața țăranilor români în perioada interbelică.'),
('978-9-73-123457-6', 'Cântecul păsărilor', 'POE', 0, NULL, NULL, 'Poezii de Nicolae Labiș, reprezentant al generației 60.'),
('978-9-73-123457-7', 'Ultima noapte de dragoste, întâia noapte de război', 'FIC', 0, NULL, NULL, 'Romanul lui Camil Petrescu despre dragostea și războiul.'),
('978-9-73-123457-8', 'Baltagul', 'FIC', 1, 'Baltagul (1965)', NULL, 'Romanul lui Mihail Sadoveanu despre justiția populară și răzbunarea.');

-- 5. AUTHORBOOK (legături între autori și cărți)
INSERT OR IGNORE INTO AuthorBook (AuthorId, ISBN, Role) VALUES
-- Cărți internaționale
(1, '978-0-14-143951-8', 0), -- Shakespeare - Romeo and Juliet
(2, '978-0-14-143956-3', 0), -- Dickens - Great Expectations
(3, '978-0-14-143956-4', 0), -- Twain - Tom Sawyer
(4, '978-0-14-143951-9', 0), -- Austen - Pride and Prejudice
(5, '978-0-14-143956-5', 0), -- Hemingway - The Old Man and the Sea
(6, '978-0-14-143956-6', 0), -- Dostoevsky - Crime and Punishment
(7, '978-0-14-143956-7', 0), -- Tolstoy - War and Peace
(8, '978-0-14-143956-8', 0), -- Orwell - 1984
(9, '978-0-14-143956-9', 0), -- Tolkien - The Hobbit
(10, '978-0-14-143957-0', 0), -- Christie - Murder on the Orient Express
(11, '978-0-14-143957-1', 0), -- Asimov - Foundation
(12, '978-0-14-143957-2', 0), -- Bradbury - Fahrenheit 451
(13, '978-0-14-143957-3', 0), -- Lee - To Kill a Mockingbird
(14, '978-0-14-143957-4', 0), -- García Márquez - One Hundred Years of Solitude
(15, '978-0-14-143957-5', 0), -- Kundera - The Unbearable Lightness of Being

-- Cărți românești
(16, '978-9-73-123456-7', 0), -- Eminescu - Luceafărul
(17, '978-9-73-123456-8', 0), -- Creangă - Amintiri din copilărie
(18, '978-9-73-123456-9', 0), -- Eliade - Maitreyi
(19, '978-9-73-123457-0', 0), -- Ionesco - Rhinocéros
(20, '978-9-73-123457-1', 0), -- Rebreanu - Ion
(21, '978-9-73-123457-2', 0), -- Petrescu - Patul lui Procust
(22, '978-9-73-123457-3', 0), -- Călinescu - Enigma Otiliei
(23, '978-9-73-123457-4', 0), -- Blaga - Luceafărul
(24, '978-9-73-123457-5', 0), -- Preda - Moromeții
(25, '978-9-73-123457-6', 0), -- Labiș - Cântecul păsărilor
(21, '978-9-73-123457-7', 0), -- Petrescu - Ultima noapte de dragoste
(26, '978-9-73-123457-8', 0); -- Sadoveanu - Baltagul (autor adăugat)

-- Adăugăm autorul Sadoveanu pentru Baltagul
INSERT OR IGNORE INTO Authors (AuthorId, FirstName, LastName, Nationality, Biography, ProfileImage) VALUES
(26, 'Mihail', 'Sadoveanu', 'Romanian', 'Romanian novelist, short story writer, and journalist, one of the most prolific Romanian writers.', NULL);

import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import styles from "../styles/Books.module.css";
import AdministratorSidebar from "../components/AdministratorSidebar";

const Books = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [searchTerm, setSearchTerm] = useState("");
  const [selectedNationality, setSelectedNationality] = useState("");
  const [books, setBooks] = useState([]);
  const [filteredBooks, setFilteredBooks] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const [nationalities, setNationalities] = useState([]);

  const trackBookView = async (isbn) => {
    const trackingKey = `book_viewed_${isbn}`;
    const hasTracked = localStorage.getItem(trackingKey);
    
    if (hasTracked) {
      console.log(`Book ${isbn} already tracked in this session, skipping...`);
      return;
    }
    
    try {
      const token = localStorage.getItem('token');
      if (token) {
        // Authenticated user - track with user ID
        const response = await fetch(`http://localhost:5058/api/recentlyviewed/track-book/${isbn}`, {
          method: 'POST',
          headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json',
          },
        });
        
        if (response.ok) {
          localStorage.setItem(trackingKey, 'true');
          console.log('Book view tracked successfully');
        } else {
          console.error('Failed to track book view:', response.status);
        }
      } else {
        // Anonymous user - track as public view
        const response = await fetch(`http://localhost:5058/api/recentlyviewed/track-book-public/${isbn}`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
        });
        
        if (response.ok) {
          localStorage.setItem(trackingKey, 'true');
          console.log('Book view tracked successfully');
        } else {
          console.error('Failed to track book view:', response.status);
        }
      }
    } catch (error) {
      console.log('Failed to track book view:', error);
    }
  };

  // Fetch books and nationalities from API
  useEffect(() => {
    const fetchData = async () => {
      try {
        setIsLoading(true);
        
        // Fetch books
        const booksResponse = await fetch('http://localhost:5058/api/books');
        const booksData = await booksResponse.json();
        
        // Fetch nationalities
        const nationalitiesResponse = await fetch('http://localhost:5058/api/nationalities');
        const nationalitiesData = await nationalitiesResponse.json();
        
        if (booksResponse.ok) {
          setBooks(booksData);
          console.log('Books:', booksData);
          setFilteredBooks(booksData);
        } else {
          setError('Failed to load books');
        }
        
        if (nationalitiesResponse.ok) {
          const formattedNationalities = [
            { value: "", label: "All Nationalities" },
            ...nationalitiesData.map(nat => ({
              value: nat.code,
              label: nat.name
            }))
          ];
          setNationalities(formattedNationalities);
        }
      } catch (error) {
        console.error('Error fetching data:', error);
        setError('Failed to load data');
      } finally {
        setIsLoading(false);
      }
    };

    fetchData();
  }, []);

  // Filter books based on search term and nationality
  useEffect(() => {
    let filtered = books;

    // Filter by nationality (check authors' nationalities)
    if (selectedNationality) {
      filtered = filtered.filter(book => 
        book.authors?.some(author => author.nationality === selectedNationality)
      );
    }

    // Filter by search term
    if (searchTerm.trim()) {
      const term = searchTerm.toLowerCase();
      filtered = filtered.filter(book => {
        const titleMatch = book.title?.toLowerCase().includes(term) || false;
        const genreMatch = book.genre?.toLowerCase().includes(term) || false;
        const descriptionMatch = book.description?.toLowerCase().includes(term) || false;
        
        // Search in authors and co-authors
        const authorMatch = book.authors?.some(author => {
          const fullName = `${author.firstName} ${author.lastName}`.toLowerCase();
          return fullName.includes(term) || 
                 author.firstName?.toLowerCase().includes(term) || 
                 author.lastName?.toLowerCase().includes(term);
        }) || false;
        
        return titleMatch || genreMatch || descriptionMatch || authorMatch;
      });
    }

    setFilteredBooks(filtered);
  }, [searchTerm, selectedNationality, books]);

  return (
    <div className={styles.booksPage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <main className={sidebarOpen ? styles.pageContentOpen : styles.pageContentClosed}>
        <h1 className={styles.title}>Looking for a book?</h1>

        <div className={styles.headerRow}>
          <input
            type="text"
            placeholder="Search by title, author, genre, or description"
            className={styles.searchBar}
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
          <select
            className={styles.nationalitySelect}
            value={selectedNationality}
            onChange={(e) => setSelectedNationality(e.target.value)}
          >
            {nationalities.map(nat => (
              <option key={nat.value} value={nat.value}>
                {nat.label}
              </option>
            ))}
          </select>
          <button className={styles.addButton} onClick={() => navigate('/books/add')}>Add book</button>
        </div>

        <section className={styles.section}>
          <h2>Available books</h2>
          
          {isLoading && (
            <div className={styles.loadingContainer}>
              <div className={styles.spinner}></div>
              <p>Loading books...</p>
            </div>
          )}

          {error && (
            <div className={styles.errorContainer}>
              <p>{error}</p>
            </div>
          )}

          {!isLoading && !error && filteredBooks.length === 0 && (
            <div className={styles.emptyContainer}>
              <p>No books found. Try adjusting your search or add a new book.</p>
            </div>
          )}

          {!isLoading && !error && filteredBooks.length > 0 && (
            <div className={styles.cardsGrid}>
              {filteredBooks.map((book) => (
                <div key={book.isbn} className={styles.card} onClick={() => navigate(`/books/${book.isbn}`)}>
                  {book.coverImage ? (
                    <img src={book.coverImage} alt={book.title} className={styles.bookCover} />
                  ) : (
                    <div className={styles.bookIcon}>📖</div>
                  )}
                  <div className={styles.bookInfo}>
                    <h3>{book.title}</h3>
                    <p className={styles.genre}>{book.genre}</p>
                    {book.isAdapted && (
                      <p className={styles.filmTitle}>Adapted: {book.filmTitle}</p>
                    )}
                    {book.authors && book.authors.length > 0 && (
                      <div className={styles.authors}>
                        {book.authors.map((author, index) => (
                          <p key={index} className={author.role === 'Author' || author.role === 0 ? styles.mainAuthor : styles.coAuthor}>
                            {author.role === 'Author' || author.role === 0 ? 'Author' : 'Co-Author'}: {author.firstName} {author.lastName}
                          </p>
                        ))}
                      </div>
                    )}
                    <div className={styles.bookDetails}>
                      <span className={styles.isbn}>ISBN: {book.isbn}</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </section>
      </main>
    </div>
  );
};

export default Books;

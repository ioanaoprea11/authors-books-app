import React, { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import BasicSidebar from "../components/BasicSidebar";
import styles from '../styles/BookProfile.module.css';

const BasicBookProfile = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [isLoading, setIsLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState('');
  const [genres, setGenres] = useState([]);
  const [nationalities, setNationalities] = useState([]);

  const navigate = useNavigate();
  const { isbn } = useParams();

  // Book data from API
  const [bookData, setBookData] = useState({
    isbn: '',
    title: '',
    genre: '',
    isAdapted: false,
    filmTitle: '',
    coverImage: null,
    description: '',
    authors: []
  });

  // Helper functions
  const getGenreName = (genreCode) => {
    const genre = genres.find(g => g.code === genreCode);
    return genre ? genre.name : genreCode;
  };

  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.code === nationalityCode);
    return nationality ? nationality.name : nationalityCode;
  };

  // API calls
  const getBookProfile = async (bookIsbn) => {
    const response = await fetch(`http://localhost:5058/api/books/${bookIsbn}`);
    const data = await response.json();
    if (!response.ok) setErrorMessage(data.message || 'Failed to load book');
    return data;
  };

  const trackBookView = async (bookIsbn) => {
    try {
      const token = localStorage.getItem('token');
      await fetch(`http://localhost:5058/api/recentlyviewed/track-book/${bookIsbn}`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });
    } catch (error) {
      console.log('Failed to track book view:', error);
    }
  };

  const getGenres = async () => {
    const response = await fetch('http://localhost:5058/api/genre');
    const data = await response.json();
    if (!response.ok) setErrorMessage('Failed to load genres');
    return data;
  };

  const getNationalities = async () => {
    const response = await fetch('http://localhost:5058/api/nationalities');
    const data = await response.json();
    if (!response.ok) setErrorMessage('Failed to load nationalities');
    return data;
  };

  useEffect(() => {
    const fetchProfile = async () => {
      setIsLoading(true);
      try {
        const [bookData, genresData, nationalitiesData] = await Promise.all([
          getBookProfile(isbn),
          getGenres(),
          getNationalities()
        ]);

        setBookData({
          isbn: bookData.isbn || '',
          title: bookData.title || '',
          genre: bookData.genre || '',
          isAdapted: bookData.isAdapted || false,
          filmTitle: bookData.filmTitle || '',
          coverImage: bookData.coverImage || null,
          description: bookData.description || '',
          authors: bookData.authors || []
        });

        console.log('Book data:', bookData);

        setGenres(genresData || []);
        setNationalities(nationalitiesData || []);
        
        // Track the book view only once when the page loads
        trackBookView(isbn);
      } catch (err) {
        console.error("Failed to fetch book data:", err);
        setErrorMessage("Failed to load book profile!");
      }
      setIsLoading(false);
    };

    if (isbn) {
      fetchProfile();
    }
  }, [isbn]);

  return (
    <div className={styles.bookProfilePage}>
      <BasicSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar}/>
      <div className={sidebarOpen ? styles.profileContentOpen : styles.profileContentClosed}>
        <h2>Book Profile</h2>

        <div className={styles.coverImageSection}>
          {bookData.coverImage ? (
            <img src={bookData.coverImage} alt="Book Cover" className={styles.coverImage} />
          ) : (
            <div className={styles.placeholderCover}>
              📖
            </div>
          )}
        </div>

        <div className={styles.bookInfo}>
          {/* Title */}
          <div className={styles.titleSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>Title:</span>
              <h3 className={styles.bookTitle}>{bookData.title}</h3>
            </div>
          </div>
          
          {/* Authors */}
          <div className={styles.authorsSection}>
            {/* Main Author */}
            <div className={styles.authorGroup}>
              <div className={styles.authorLabel} style={{textAlign: 'center'}}>Author</div>
                <div className={styles.authorName}>
                  {bookData.authors.find(author => author.role === 'Author' || author.role === 0)?.firstName} {bookData.authors.find(author => author.role === 'Author' || author.role === 0)?.lastName}
                </div>
            </div>

            {/* Co-authors */}
            {bookData.authors.filter(author => author.role === 'CoAuthor' || author.role === 1).length > 0 && (
              <div className={styles.coAuthorsGroup}>
                <div className={styles.coAuthorsLabel}>Co-authors</div>
                <div className={styles.coAuthorsList}>
                  {bookData.authors
                    .filter(author => author.role === 'CoAuthor' || author.role === 1)
                    .map((coAuthor, index) => (
                      <div key={index} className={styles.coAuthorItem}>
                        {coAuthor.firstName} {coAuthor.lastName}
                      </div>
                    ))}
                </div>
              </div>
            )}
          </div>

          {/* Genre */}
          <div className={styles.genreSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>Genre:&nbsp;</span>
                <span className={styles.genreValue}>{getGenreName(bookData.genre)}</span>
            </div>
          </div>

          {/* Film Adaptation */}
          <div className={styles.adaptationSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>Adapted to Film:</span>
                <div className={styles.adaptationValue}>
                  {bookData.isAdapted ? "Yes" : "No"}
                  {bookData.isAdapted && bookData.filmTitle && (
                    <div className={styles.filmTitle}>
                      Film: {bookData.filmTitle}
                    </div>
                  )}
                </div>
            </div>
          </div>

          {/* Description */}
          <div className={styles.descriptionSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>Description:</span>
              <p className={styles.descriptionValue}>{bookData.description}</p>
            </div>
          </div>

          {/* ISBN - READ ONLY */}
          <div className={styles.isbnSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>ISBN Code:&nbsp;</span>
              <span className={styles.isbnValue}>{bookData.isbn}</span>
            </div>
          </div>
        </div>

        {isLoading && (
          <div className={styles.loadingOverlay}>
            <div className={styles.spinner}></div>
          </div>
        )}

        {errorMessage && (
          <div className={styles.errorContainer}>
            {errorMessage}
          </div>
        )}
      </div>
    </div>
  );
};

export default BasicBookProfile;
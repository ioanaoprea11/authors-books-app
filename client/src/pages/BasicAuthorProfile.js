import React, { useState, useEffect, useRef } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import BasicSidebar from "../components/BasicSidebar";
import styles from '../styles/AuthorProfile.module.css';

const BasicAuthorProfile = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [isLoading, setIsLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState('');
  const [nationalities, setNationalities] = useState([]);
  const [genres, setGenres] = useState([]);
  const hasTrackedView = useRef(false);

  const navigate = useNavigate();
  const { id } = useParams();

  // Author data from API
  const [authorData, setAuthorData] = useState({
    authorId: null,
    firstName: '',
    lastName: '',
    nationality: '',
    description: '',
    profileImage: null,
    books: []
  });

  // Helper function to get nationality name from code
  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.code === nationalityCode);
    return nationality ? nationality.name : nationalityCode;
  };

  // Helper function to get genre name from code
  const getGenreName = (genreCode) => {
    const genre = genres.find(g => g.code === genreCode);
    return genre ? genre.name : genreCode;
  };

  const getAuthorProfile = async (authorId) => {
    const response = await fetch(`http://localhost:5058/api/authors/${authorId}`);
    const data = await response.json();
    if (!response.ok) setErrorMessage(data.message || 'Failed to load author');
    return data;
  };

  const trackAuthorView = async (authorId) => {
    try {
      const token = localStorage.getItem('token');
      await fetch(`http://localhost:5058/api/recentlyviewed/track-author/${authorId}`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });
    } catch (error) {
      console.log('Failed to track author view:', error);
    }
  };

  const getNationalities = async () => {
    const response = await fetch('http://localhost:5058/api/nationalities');
    const data = await response.json();
    if (!response.ok) setErrorMessage('Failed to load nationalities');
    return data;
  };

  const getGenres = async () => {
    const response = await fetch('http://localhost:5058/api/genre');
    const data = await response.json();
    if (!response.ok) setErrorMessage('Failed to load genres');
    return data;
  };

  useEffect(() => {
    const fetchProfile = async () => {
      setIsLoading(true);
      try {
        const [authorData, nationalitiesData, genresData] = await Promise.all([
          getAuthorProfile(id),
          getNationalities(),
          getGenres()
        ]);

        setAuthorData({
          authorId: authorData.authorId || null,
          firstName: authorData.firstName || '',
          lastName: authorData.lastName || '',
          nationality: authorData.nationality || '',
          description: authorData.description || '',
          profileImage: authorData.profileImage || null,
          books: authorData.books || []
        });

        setNationalities(nationalitiesData || []);
        setGenres(genresData || []);
      } catch (err) {
        console.error("Failed to fetch author data:", err);
        setErrorMessage("Failed to load author profile!");
      }
      setIsLoading(false);
    };

    if (id) {
      fetchProfile();
    }
  }, [id]);

  // Separate useEffect for tracking - runs only once when component mounts
  useEffect(() => {
    if (id && !hasTrackedView.current) {
      console.log(`=== Tracking author view for id: ${id} ===`);
      trackAuthorView(id);
    }
  }, [id]);

  return (
    <div className={styles.profilePage}>
      <BasicSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar}/>
      <div className={sidebarOpen ? styles.profileContentOpen : styles.profileContentClosed}>
        <h2>Author Profile</h2>

        <div className={styles.uploadProfilePic}>
          {authorData.profileImage ? (
            <img src={authorData.profileImage} alt="Profile" className={styles.profileImage} />
          ) : (
            <div className={styles.placeholderPic}>
              {authorData.firstName?.charAt(0) || '?'}{authorData.lastName?.charAt(0) || ''}
            </div>
          )}
        </div>

        <div className={styles.profileForm}>
          <div className={styles.authorInfo}>
            <div className={styles.nameSection}>
              <div className={styles.detailRow}>
                <span className={styles.label}>First Name:</span>
                <span className={styles.value}>{authorData.firstName}</span>
              </div>

              <div className={styles.detailRow}>
                <span className={styles.label}>Last Name:</span>
                <span className={styles.value}>{authorData.lastName}</span>
              </div>
            </div>

            <div className={styles.authorDetails}>
              <div className={styles.detailRow}>
                <span className={styles.label}>Nationality:</span>
                <span className={styles.value}>{getNationalityName(authorData.nationality)}</span>
              </div>

              <div className={styles.descriptionSection}>
                <span className={styles.label}>Description:</span>
                <p className={styles.description}>{authorData.description}</p>
              </div>
            </div>
          </div>

          <div className={styles.booksSection}>
            <h4>Published Books</h4>
            <div className={styles.booksList}>
              {authorData.books && authorData.books.length > 0 ? (
                authorData.books.map(book => (
                  <div key={book.isbn} className={styles.bookItem}>
                    <div className={styles.bookInfo}>
                      <h5>{book.title}</h5>
                      <p>{getGenreName(book.genre)}</p>
                      {book.isAdapted && book.filmTitle && (
                        <p className={styles.filmTitle}>Adapted: {book.filmTitle}</p>
                      )}
                    </div>
                  </div>
                ))
              ) : (
                <p className={styles.noBooks}>No books found for this author.</p>
              )}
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

export default BasicAuthorProfile;
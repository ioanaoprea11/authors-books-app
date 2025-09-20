import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import styles from "../styles/AdministratorDashboard.module.css";
import AdministratorSidebar from "../components/AdministratorSidebar";

const AdministratorDashboard = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const navigate = useNavigate();

  // Get user data from localStorage
  const [user, setUser] = useState(null);
  const [recentlyViewedAuthors, setRecentlyViewedAuthors] = useState([]);
  const [recentlyViewedBooks, setRecentlyViewedBooks] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [nationalities, setNationalities] = useState([]);
  
  useEffect(() => {
    const userData = localStorage.getItem("user");
    if (userData) {
      setUser(JSON.parse(userData));
    }
    
    // Fetch recently viewed items
    fetchRecentlyViewedItems();
    fetchNationalities();
  }, []);

  const fetchRecentlyViewedItems = async () => {
    try {
      setIsLoading(true);
      const token = localStorage.getItem('token');
      const headers = {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      };
      
      const [authorsResponse, booksResponse] = await Promise.all([
        fetch('http://localhost:5058/api/recentlyviewed/authors', { headers }),
        fetch('http://localhost:5058/api/recentlyviewed/books', { headers })
      ]);

      if (authorsResponse.ok) {
        const authorsData = await authorsResponse.json();
        console.log('Recently viewed authors:', authorsData);
        setRecentlyViewedAuthors(authorsData);
      }

      if (booksResponse.ok) {
        const booksData = await booksResponse.json();
        console.log('Recently viewed books:', booksData);
        setRecentlyViewedBooks(booksData);
      }
    } catch (error) {
      console.error('Error fetching recently viewed items:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleAuthorClick = (authorId) => {
    navigate(`/authors/${authorId}`);
  };

  const handleBookClick = (isbn) => {
    navigate(`/books/${isbn}`);
  };

  const fetchNationalities = async () => {
    try {
      const response = await fetch('http://localhost:5058/api/nationalities');
      if (response.ok) {
        const data = await response.json();
        setNationalities(data);
      }
    } catch (error) {
      console.error('Error fetching nationalities:', error);
    }
  };

  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.code === nationalityCode);
    return nationality ? nationality.name : nationalityCode;
  };

  const adminName = user ? user.firstName : "Administrator";

  return (
    <div className={styles.adminDashboard}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <main className={sidebarOpen ? styles.dashboardContentOpen : styles.dashboardContentClosed}>
        <h1 className={styles.dashboardTitle}>
          Welcome, <span className={styles.highlight}>{adminName}</span>
        </h1>

        <section className={styles.section}>
          <h2>Recently Viewed Authors</h2>
          <div className={styles.slide}>
            {isLoading ? (
              <div className={styles.loading}>Loading...</div>
            ) : recentlyViewedAuthors.length > 0 ? (
              recentlyViewedAuthors.map((author) => (
                <div 
                  className={styles.card} 
                  key={author.authorId + "-author"}
                  onClick={() => handleAuthorClick(author.authorId)}
                >
                  <h3>{author.firstName} {author.lastName}</h3>
                  <p>{getNationalityName(author.nationality)}</p>
                </div>
              ))
            ) : (
              <div className={styles.emptyState}>No recently viewed authors</div>
            )}
          </div>
        </section>

        <section className={styles.section}>
          <h2>Recently Viewed Books</h2>
          <div className={styles.slide}>
            {isLoading ? (
              <div className={styles.loading}>Loading...</div>
            ) : recentlyViewedBooks.length > 0 ? (
              recentlyViewedBooks.map((book) => (
                <div 
                  className={styles.card} 
                  key={book.isbn + "-book"}
                  onClick={() => handleBookClick(book.isbn)}
                >
                  <h3>{book.title}</h3>
                  <p>{book.authors?.map(author => `${author.firstName} ${author.lastName}`).join(', ') || 'Unknown Author'}</p>
                </div>
              ))
            ) : (
              <div className={styles.emptyState}>No recently viewed books</div>
            )}
          </div>
        </section>
      </main>
    </div>
  );
};

export default AdministratorDashboard;


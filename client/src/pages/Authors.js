import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import styles from "../styles/Authors.module.css";
import AdministratorSidebar from "../components/AdministratorSidebar";

const Authors = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [searchTerm, setSearchTerm] = useState("");
  const [authors, setAuthors] = useState([]);
  const [filteredAuthors, setFilteredAuthors] = useState([]);
  const [nationalities, setNationalities] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  // Fetch authors and nationalities from API
  useEffect(() => {
    const fetchData = async () => {
      try {
        setIsLoading(true);
        
        // Fetch authors
        const authorsResponse = await fetch('http://localhost:5058/api/authors');
        const authorsData = await authorsResponse.json();
        
        // Fetch nationalities
        const nationalitiesResponse = await fetch('http://localhost:5058/api/nationalities');
        const nationalitiesData = await nationalitiesResponse.json();
        
        if (authorsResponse.ok) {
          setAuthors(authorsData);
          setFilteredAuthors(authorsData);
        } else {
          setError('Failed to load authors');
        }
        
        if (nationalitiesResponse.ok) {
          setNationalities(nationalitiesData);
        }

        console.log('Authors:', authorsData);
      } catch (error) {
        console.error('Error fetching data:', error);
        setError('Failed to load data');
      } finally {
        setIsLoading(false);
      }
    };

    fetchData();
  }, []);

  // Filter authors based on search term
  useEffect(() => {
    if (!searchTerm.trim()) {
      setFilteredAuthors(authors);
      return;
    }

    const term = searchTerm.toLowerCase();
    const filtered = authors.filter(author => {
      const firstName = author.firstName?.toLowerCase() || '';
      const lastName = author.lastName?.toLowerCase() || '';
      const nationality = author.nationality?.toLowerCase() || '';
      const description = author.description?.toLowerCase() || '';
      
      return firstName.includes(term) || 
             lastName.includes(term) || 
             nationality.includes(term) ||
             description.includes(term);
    });
    
    setFilteredAuthors(filtered);
  }, [searchTerm, authors]);

  // Helper function to get nationality name from code
  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.code === nationalityCode);
    return nationality ? nationality.name : nationalityCode;
  };

  return (
    <div className={styles.authorsPage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <main className={sidebarOpen ? styles.pageContentOpen : styles.pageContentClosed}>
        <h1 className={styles.title}>Looking for an author?</h1>

        <div className={styles.headerRow}>
          <input
            type="text"
            placeholder="Search by author name"
            className={styles.searchBar}
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
          <button className={styles.addButton} onClick={() => navigate('/authors/add')}>Add author</button>
        </div>

        <section className={styles.section}>
          <h2>Available authors</h2>
          
          {isLoading && (
            <div className={styles.loadingContainer}>
              <div className={styles.spinner}></div>
              <p>Loading authors...</p>
            </div>
          )}

          {error && (
            <div className={styles.errorContainer}>
              <p>{error}</p>
            </div>
          )}

          {!isLoading && !error && filteredAuthors.length === 0 && (
            <div className={styles.emptyContainer}>
              <p>No authors found. Try adjusting your search or add a new author.</p>
            </div>
          )}

          {!isLoading && !error && filteredAuthors.length > 0 && (
            <div className={styles.cardsGrid}>
              {filteredAuthors.map((author) => (
                <div key={author.authorId} className={styles.card} onClick={() => navigate(`/authors/${author.authorId}`)}>
                  {author.profileImage ? (
                    <img src={author.profileImage} alt={`${author.firstName} ${author.lastName}`} className={styles.profileImage} />
                  ) : (
                    <div className={styles.avatar}>{author.lastName?.charAt(0) || '?'}</div>
                  )}
                  <div className={styles.authorInfo}>
                    <h3>{`${author.firstName} ${author.lastName}`}</h3>
                    <p className={styles.nationality}>{getNationalityName(author.nationality)}</p>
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

export default Authors;


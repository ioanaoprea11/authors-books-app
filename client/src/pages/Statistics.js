import React, { useState, useEffect, useRef } from 'react';
import AdministratorSidebar from "../components/AdministratorSidebar";
import styles from '../styles/Statistics.module.css';

const Statistics = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);

  // Section 2 - Nationality selection
  const [selectedNationality, setSelectedNationality] = useState("");
  const [authorCount, setAuthorCount] = useState(0);

  // Section 3 - Author search
  const [authorSearchName, setAuthorSearchName] = useState("");
  const [authorBookResults, setAuthorBookResults] = useState([]);
  const [isLoading, setIsLoading] = useState(false);
  const [authorSuggestions, setAuthorSuggestions] = useState([]);
  const [showAuthorSuggestions, setShowAuthorSuggestions] = useState(false);
  const [selectedAuthor, setSelectedAuthor] = useState(null);
  const inputRef = useRef(null);

  // Real data from APIs
  const [booksByGenre, setBooksByGenre] = useState([]);
  const [authorsByNationality, setAuthorsByNationality] = useState([]);
  const [nationalities, setNationalities] = useState([]);
  const [genres, setGenres] = useState([]);

  // Fetch statistics data on component mount
  useEffect(() => {
    fetchBooksByGenre();
    fetchAuthorsByNationality();
    fetchNationalities();
    fetchGenres();
  }, []);

  const fetchBooksByGenre = async () => {
    try {
      const response = await fetch('http://localhost:5058/api/statistics/books-by-genre');
      if (response.ok) {
        const data = await response.json();
        setBooksByGenre(data);
        console.log(data);
      }
    } catch (error) {
      console.error('Error fetching books by genre:', error);
    }
  };

  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.value === nationalityCode);
    return nationality ? nationality.label : nationalityCode;
  };

  const getGenreName = (genreCode) => {
    const genre = genres.find(g => g.code === genreCode);
    return genre ? genre.name : genreCode;
  };

  const fetchAuthorsByNationality = async () => {
    try {
      const response = await fetch('http://localhost:5058/api/statistics/authors-by-nationality');
      if (response.ok) {
        const data = await response.json();
        setAuthorsByNationality(data);
      }
    } catch (error) {
      console.error('Error fetching authors by nationality:', error);
    }
  };

  const fetchNationalities = async () => {
    try {
      const response = await fetch('http://localhost:5058/api/nationalities');
      if (response.ok) {
        const data = await response.json();
        // Add default option and format for dropdown
        const formattedNationalities = [
          { value: "", label: "Select Nationality" },
          ...data.map(nat => ({ value: nat.code, label: nat.name }))
        ];
        setNationalities(formattedNationalities);
      }
    } catch (error) {
      console.error('Error fetching nationalities:', error);
    }
  };

  const fetchGenres = async () => {
    try {
      const response = await fetch('http://localhost:5058/api/genre');
      if (response.ok) {
        const data = await response.json();
        setGenres(data);
      }
    } catch (error) {
      console.error('Error fetching genres:', error);
    }
  };

  const searchAuthors = async (searchTerm) => {
    if (searchTerm.length < 2) {
      setAuthorSuggestions([]);
      setShowAuthorSuggestions(false);
      return;
    }

    try {
      const response = await fetch(`http://localhost:5058/api/books/authors/search?searchTerm=${encodeURIComponent(searchTerm)}`);
      const data = await response.json();
      if (response.ok) {
        setAuthorSuggestions(data);
        setShowAuthorSuggestions(true);
      }
    } catch (error) {
      console.error('Error searching authors:', error);
    }
  };


  const selectAuthor = (author) => {
    setSelectedAuthor(author);
    setAuthorSearchName(`${author.firstName} ${author.lastName}`);
    setShowAuthorSuggestions(false);
    setAuthorSuggestions([]);
    // Automatically search for this author's books
    searchAuthorBooks(author);
  };

  const searchAuthorBooks = async (author = null) => {
    const authorToSearch = author || selectedAuthor;
    if (!authorToSearch) return;
    
    setIsLoading(true);
    try {
      const response = await fetch(`http://localhost:5058/api/statistics/author-books-by-id/${authorToSearch.authorId}`);
      if (response.ok) {
        const data = await response.json();
        // Convert single result to array format for consistency
        setAuthorBookResults([data]);
      } else {
        setAuthorBookResults([]);
      }
    } catch (error) {
      console.error('Error searching author books:', error);
      setAuthorBookResults([]);
    } finally {
      setIsLoading(false);
    }
  };

  const handleNationalityChange = (e) => {
    const nationalityCode = e.target.value;
    setSelectedNationality(nationalityCode);
    
    // Find the count for the selected nationality
    const nationalityData = authorsByNationality.find(item => item.nationality === nationalityCode);
    setAuthorCount(nationalityData ? nationalityData.authorCount : 0);
  };

  const handleAuthorInputChange = (e) => {
    const searchTerm = e.target.value;
    setAuthorSearchName(searchTerm);
    setSelectedAuthor(null);
    setAuthorBookResults([]);
    
    if (searchTerm.length >= 2) {
      searchAuthors(searchTerm);
    } else {
      setAuthorSuggestions([]);
      setShowAuthorSuggestions(false);
    }
  };

  const maxCount = Math.max(4, ...booksByGenre.map(item => item.bookCount));

  return (
    <div className={styles.statisticsPage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <main className={sidebarOpen ? styles.pageContentOpen : styles.pageContentClosed}>
        <h1 className={styles.title}>Statistics</h1>

        {/* Section 1: Books by Genre */}
        <div className={styles.section}>
          <h2 className={styles.sectionTitle}>Number of books by genre</h2>
          <div className={styles.genreStats}>
            <div className={styles.chartContainer}>
              <div className={styles.chart}>
                {/* Y-axis labels */}
                <div className={styles.yAxisLabels}>
                  <div className={styles.yAxisLabel}>{maxCount}</div>
                  <div className={styles.yAxisLabel}>{Math.round(maxCount * 0.75)}</div>
                  <div className={styles.yAxisLabel}>{Math.round(maxCount * 0.5)}</div>
                  <div className={styles.yAxisLabel}>{Math.round(maxCount * 0.25)}</div>
                  <div className={styles.yAxisLabel}>0</div>
                </div>
                
                {/* Bars */}
                {booksByGenre.map((item, index) => (
                  <div key={index} className={styles.barContainer}>
                    <div 
                      className={styles.bar}
                      style={{ 
                        height: `${((item.bookCount || 0) / maxCount) * 250}px`
                      }}
                    />
                    <span className={styles.barLabel}>{getGenreName(item.genre)}</span>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>

        {/* Section 2: Authors by Nationality */}
        <div className={styles.section}>
          <h2 className={styles.sectionTitle}>Number of Authors</h2>
          <div className={styles.nationalitySection}>
            <div className={styles.nationalityRow}>
              <span className={styles.nationalityLabel}>Select Nationality</span>
              <select
                className={styles.nationalitySelect}
                value={selectedNationality}
                onChange={handleNationalityChange}
              >
                {nationalities.map(nat => (
                  <option key={nat.value} value={nat.value}>
                    {nat.label}
                  </option>
                ))}
              </select>
              {selectedNationality && (
                <div className={styles.authorCountDisplay}>
                  Number of authors with nationality {nationalities.find(nat => nat.value === selectedNationality)?.label || selectedNationality}: <span className={styles.countNumber}>{authorCount}</span>
                </div>
              )}
            </div>
          </div>
        </div>

        {/* Section 3: Author Book Counts */}
        <div className={styles.section}>
          <h2 className={styles.sectionTitle}>Complete the Fields</h2>
          <div className={styles.authorSearchSection}>
            <div className={styles.authorSearchRow}>
              <div className={styles.inputGroup}>
                <label>Author Name</label>
                <div className={styles.authorSearchContainer}>
                <input
                    ref={inputRef}
                  type="text"
                    value={authorSearchName}
                    onChange={handleAuthorInputChange}
                    placeholder="Type author name to search..."
                  className={styles.authorInput}
                />
                  {showAuthorSuggestions && authorSuggestions.length > 0 && (
                    <div className={styles.suggestionsDropdown}>
                      {authorSuggestions.map(author => (
                        <div 
                          key={author.authorId}
                          className={styles.suggestionItem}
                          onClick={() => selectAuthor(author)}
                        >
                          <div className={styles.authorName}>{author.firstName} {author.lastName}</div>
                          <div className={styles.authorNationality}>{getNationalityName(author.nationality)}</div>
                        </div>
                      ))}
                    </div>
                  )}
              </div>
              </div>
            </div>
            
            {authorBookResults.length > 0 && (
              <div className={styles.resultsSection}>
                {authorBookResults.map((author, index) => (
                  <div key={index} className={styles.resultItem}>
                    <div className={styles.authorName}>{author.authorName}</div>
                    <div className={styles.authorDetails}>
                      <span>Nationality: {getNationalityName(author.nationality)}&nbsp;</span>
                      <span className={styles.resultNumber}>Books: {author.bookCount}</span>
                    </div>
                </div>
                ))}
                </div>
            )}
            {authorSearchName && authorBookResults.length === 0 && !isLoading && (
              <div className={styles.noResults}>
                No authors found with the name "{authorSearchName}"
              </div>
            )}
          </div>
        </div>
      </main>
    </div>
  );
};

export default Statistics;

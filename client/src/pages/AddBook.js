import React, { useState, useEffect } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import AdministratorSidebar from "../components/AdministratorSidebar";
import styles from '../styles/AddBook.module.css';

const AddBook = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const location = useLocation();

  const [title, setTitle] = useState("");
  const [coverImage, setCoverImage] = useState(null);
  const [coverPreview, setCoverPreview] = useState(null);
  const [genre, setGenre] = useState("");
  const [isAdapted, setIsAdapted] = useState(false);
  const [filmTitle, setFilmTitle] = useState("");
  const [description, setDescription] = useState("");
  const [isbnCode, setIsbnCode] = useState("");
  const [message, setMessage] = useState("");
  const [errorMessage, setErrorMessage] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  const [mainAuthor, setMainAuthor] = useState({
    type: 'new',
    existingAuthorId: null,
    firstName: '',
    lastName: '',
    nationality: '',
    searchTerm: ''
  });

  const [coAuthors, setCoAuthors] = useState([]);
  const [nationalities, setNationalities] = useState([]);
  const [genres, setGenres] = useState([]);
  const [authorSuggestions, setAuthorSuggestions] = useState([]);
  const [showAuthorSuggestions, setShowAuthorSuggestions] = useState(false);

  const navigate = useNavigate();

  // Helper function to get nationality name from code
  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.code === nationalityCode);
    return nationality ? nationality.name : nationalityCode;
  };

  // Fetch nationalities and genres from API
  useEffect(() => {
    const fetchData = async () => {
      try {
        // Fetch nationalities
        const nationalitiesResponse = await fetch('http://localhost:5058/api/nationalities');
        const nationalitiesData = await nationalitiesResponse.json();
        if (nationalitiesResponse.ok) {
          setNationalities(nationalitiesData);
        }

        // Fetch genres
        const genresResponse = await fetch('http://localhost:5058/api/genre');
        const genresData = await genresResponse.json();
        if (genresResponse.ok) {
          setGenres(genresData);
        }
      } catch (error) {
        console.error('Error fetching data:', error);
        setErrorMessage('Failed to load data');
      }
    };

    fetchData();
  }, []);

  // Check if we're in edit mode and prefill data
  useEffect(() => {
    if (location.state?.editMode && location.state?.bookData) {
      const bookData = location.state.bookData;
      setTitle(bookData.title || "");
      setCoverPreview(bookData.coverImage || null);
      setGenre(bookData.genre || "");
      setIsAdapted(bookData.isAdapted || false);
      setFilmTitle(bookData.filmTitle || "");
      setDescription(bookData.description || "");
      setIsbnCode(bookData.isbnCode || "");
      
      // Handle main author
      if (bookData.authors && bookData.authors.length > 0) {
        const mainAuthorData = bookData.authors.find(a => a.role === 'Author');
        if (mainAuthorData) {
          setMainAuthor({
            type: 'existing',
            existingAuthorId: mainAuthorData.authorId,
            firstName: mainAuthorData.firstName,
            lastName: mainAuthorData.lastName,
            nationality: mainAuthorData.nationality,
            profileImage: null,
            profilePreview: mainAuthorData.profileImage
          });
        }
        
        // Handle co-authors
        const coAuthorsData = bookData.authors.filter(a => a.role === 'CoAuthor');
        setCoAuthors(coAuthorsData.map(author => ({
          type: 'existing',
          existingAuthorId: author.authorId,
          firstName: author.firstName,
          lastName: author.lastName,
          nationality: author.nationality,
          profileImage: null,
          profilePreview: author.profileImage
        })));
      }
    }
  }, [location.state]);

  const onCoverImageChange = (e) => {
    const file = e.target.files?.[0];
    if (file) {
      setCoverImage(file);
      setCoverPreview(URL.createObjectURL(file));
    }
  };

  // Author search functionality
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

  const selectExistingAuthor = (author, isMainAuthor = true) => {
    const authorData = {
      type: 'existing',
      existingAuthorId: author.authorId,
      firstName: author.firstName,
      lastName: author.lastName,
      nationality: author.nationality,
      searchTerm: `${author.firstName} ${author.lastName}`,
      profilePreview: author.profileImage
    };

    if (isMainAuthor) {
      setMainAuthor(authorData);
    } else {
      // This will be handled in the co-author section
      return authorData;
    }
  };


  const handleMainAuthorChange = (field, value) => {
    setMainAuthor(prev => ({
      ...prev,
      [field]: value
    }));
  };

  const addCoAuthor = () => {
    setCoAuthors([...coAuthors, {
      firstName: '',
      lastName: '',
      nationality: ''
    }]);
  };

  const removeCoAuthor = (index) => {
    setCoAuthors(coAuthors.filter((_, i) => i !== index));
  };

  const updateCoAuthor = (index, field, value) => {
    const updated = [...coAuthors];
    updated[index][field] = value;
    setCoAuthors(updated);
  };

  const generateISBN = () => {
    // Prefix (3 cifre): 978 sau 979
    const prefix = Math.random() < 0.5 ? "978" : "979";
    
    // Identificator țară (3 cifre) - mapat din naționalitatea autorului principal
    const countryCode = getCountryCodeFromNationality(mainAuthor.nationality);
    
    // Identificator publicație (6 cifre) - generat aleator
    const publicationId = Math.floor(Math.random() * 1000000).toString().padStart(6, '0');
    
    // Primele 12 cifre pentru calcularea cifrei de control
    const first12 = prefix + countryCode + publicationId;
    
    // Calcularea cifrei de control (suma primelor 12 cifre modulo 13)
    let sum = 0;
    for (let i = 0; i < 12; i++) {
      sum += parseInt(first12[i]) * (i % 2 === 0 ? 1 : 3);
    }
    const checkDigit = (10 - (sum % 10)) % 10;
    
    const isbn = first12 + checkDigit;
    setIsbnCode(isbn);
  };

  const getCountryCodeFromNationality = (nationality) => {
    // Maparea naționalităților la codurile de țară pentru ISBN
    const nationalityToCode = {
      "American": "000",
      "British": "111", 
      "French": "600",
      "German": "601",
      "Italian": "602",
      "Spanish": "603",
      "Russian": "604",
      "Japanese": "605",
      "Chinese": "606",
      "Indian": "607",
      "Brazilian": "950",
      "Canadian": "951",
      "Australian": "952",
      "Mexican": "953",
      "Irish": "954",
      "Portuguese": "955",
      "Greek": "956",
      "Turkish": "957",
      "Polish": "958",
      "Czech": "959",
      "Hungarian": "960",
      "Romanian": "961"
    };
    
    return nationalityToCode[nationality] || "000";
  };

  // Function to check ISBN uniqueness
  const checkISBNUniqueness = async (isbn) => {
    try {
      const response = await fetch('http://localhost:5058/api/books');
      if (response.ok) {
        const books = await response.json();
        const existingISBNs = books.map(book => book.isbn);
        console.log('Existing ISBNs:', existingISBNs);
        return !existingISBNs.includes(isbn);
      }
      return true; // If we can't check, assume it's unique
    } catch (error) {
      console.error('Error checking ISBN uniqueness:', error);
      return true; // If we can't check, assume it's unique
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    // Validation
    console.log('Validation check:');
    console.log('Title:', title);
    console.log('Genre:', genre);
    console.log('MainAuthor:', mainAuthor);
    console.log('IsAdapted:', isAdapted);
    console.log('ISBN:', isbnCode);


    if (!isbnCode) {
      setErrorMessage("ISBN is required");
      return;
    }

    const isISBNUnique = await checkISBNUniqueness(isbnCode);
    if (!isISBNUnique) {
      setErrorMessage("ISBN already exists. Please generate a new ISBN.");
      return;
    } 

    if (!title.trim()) {
      setErrorMessage("Book title is required");
      return;
    }
    
    if (!mainAuthor.firstName.trim() || !mainAuthor.lastName.trim()) {
      setErrorMessage("Main author name is required");
      return;
    }
    
    if (mainAuthor.type === 'new' && !mainAuthor.nationality) {
      setErrorMessage("Main author nationality is required");
      return;
    }
    
    if (!genre) {
      setErrorMessage("Book genre is required");
      return;
    }

    try {
      setIsLoading(true);
      setErrorMessage("");

      const formData = new FormData();
      formData.append('title', title);
      formData.append('genre', genre);
      formData.append('isAdapted', isAdapted.toString());
      formData.append('description', description);
      formData.append('isbn', isbnCode);
      
      if (filmTitle) {
        formData.append('filmTitle', filmTitle);
      }
      
      if (coverImage) {
        formData.append('coverImage', coverImage);
      }

      // Main author
      if (mainAuthor.type === 'existing') {
        formData.append('mainAuthorExistingId', mainAuthor.existingAuthorId.toString());
        formData.append('mainAuthorFirstName', mainAuthor.firstName);
        formData.append('mainAuthorLastName', mainAuthor.lastName);
        formData.append('mainAuthorNationality', getNationalityName(mainAuthor.nationality));
      } else {
        formData.append('mainAuthorFirstName', mainAuthor.firstName);
        formData.append('mainAuthorLastName', mainAuthor.lastName);
        formData.append('mainAuthorNationality', mainAuthor.nationality);
      }

      // Co-authors - trimite ca liste separate
      coAuthors.forEach((coAuthor, index) => {
        if (coAuthor.type === 'existing') {
          formData.append(`coAuthorsExistingId`, coAuthor.existingAuthorId.toString());
          formData.append(`coAuthorsFirstName`, coAuthor.firstName);
          formData.append(`coAuthorsLastName`, coAuthor.lastName);
          formData.append(`coAuthorsNationality`, getNationalityName(coAuthor.nationality));
        } else {
          formData.append(`coAuthorsFirstName`, coAuthor.firstName);
          formData.append(`coAuthorsLastName`, coAuthor.lastName);
          formData.append(`coAuthorsNationality`, coAuthor.nationality);
        }
      });

      // Debug logging
      console.log('Form data being sent:');
      for (let [key, value] of formData.entries()) {
        console.log(`${key}: ${value}`);
      }

      const token = localStorage.getItem('token');
      const response = await fetch('http://localhost:5058/api/books', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
        },
        body: formData
      });

      if (response.ok) {
        const bookData = await response.json();
        setMessage("Book saved successfully!");
        setTimeout(() => {
          setMessage("");
          navigate('/books');
        }, 1000);
      } else {
        const errorData = await response.json();
        setErrorMessage(errorData.message || 'Failed to save book');
      }
    } catch (error) {
      console.error('Error saving book:', error);
      setErrorMessage('An error occurred while saving the book');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className={styles.addBookPage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <main className={sidebarOpen ? styles.pageContentOpen : styles.pageContentClosed}>
        <h1 className={styles.title}>
          {location.state?.editMode ? "Edit Book" : "About this book"}
        </h1>

        <div className={styles.uploadCoverImage}>
          {coverPreview ? (
            <img src={coverPreview} alt="Book Cover" className={styles.coverImage} />
          ) : (
            <div className={styles.placeholderCover}>Book Cover</div>
          )}
          <label className={styles.coverUploadButton}>
            Upload Cover Image
            <input type="file" accept="image/*" onChange={onCoverImageChange} />
          </label>
        </div>

        <form className={styles.form} onSubmit={handleSubmit}>
          {/* Title - centered */}
          <div className={styles.titleSection}>
            <div className={styles.inputGroup}>
              <label>Book Title</label>
              <input 
                type="text" 
                value={title} 
                onChange={(e) => setTitle(e.target.value)} 
                placeholder="Enter book title" 
                className={styles.titleInput}
              />
            </div>
          </div>

          {/* Main Author section */}
          <div className={styles.authorSection}>
            <h3>Main Author</h3>
            
            {/* Author type selection */}
            <div className={styles.authorTypeSelection}>
              <label className={styles.radioLabel}>
                <input 
                  type="radio" 
                  name="mainAuthorType" 
                  value="existing" 
                  checked={mainAuthor.type === 'existing'}
                  onChange={() => setMainAuthor(prev => ({ ...prev, type: 'existing' }))}
                />
                Select Existing Author
              </label>
              <label className={styles.radioLabel}>
                <input 
                  type="radio" 
                  name="mainAuthorType" 
                  value="new" 
                  checked={mainAuthor.type === 'new'}
                  onChange={() => setMainAuthor(prev => ({ ...prev, type: 'new' }))}
                />
                Add New Author
              </label>
            </div>

            {mainAuthor.type === 'existing' ? (
              <div className={styles.existingAuthorSection}>
                <div className={styles.inputGroup}>
                  <label>Search Author</label>
                  <input 
                    type="text" 
                    value={mainAuthor.searchTerm || ''}
                    onChange={(e) => {
                      const searchTerm = e.target.value;
                      setMainAuthor(prev => ({ ...prev, searchTerm }));
                      if (searchTerm.length >= 2) {
                        searchAuthors(searchTerm);
                      }
                    }}
                    placeholder="Type author name to search..." 
                  />
                  {showAuthorSuggestions && authorSuggestions.length > 0 && (
                    <div className={styles.suggestionsDropdown}>
                      {authorSuggestions.map(author => (
                        <div 
                          key={author.authorId}
                          className={styles.suggestionItem}
                          onClick={() => {
                            selectExistingAuthor(author, true);
                            setShowAuthorSuggestions(false);
                          }}
                        >
                          <div className={styles.authorInfo}>
                            <strong>{author.firstName} {author.lastName}</strong>
                            <span className={styles.authorNationality}>{getNationalityName(author.nationality)}</span>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
                {mainAuthor.existingAuthorId && (
                  <div className={styles.selectedAuthor}>
                    <div className={styles.authorPreview}>
                      {mainAuthor.profilePreview && (
                        <img src={mainAuthor.profilePreview} alt="Author" className={styles.authorImage} />
                      )}
                      <div className={styles.authorDetails}>
                        <strong>{mainAuthor.firstName} {mainAuthor.lastName}</strong>
                        <span>{getNationalityName(mainAuthor.nationality)}</span>
                      </div>
                    </div>
                    <button 
                      type="button" 
                      className={styles.removeSelectedAuthorButton}
                      onClick={() => {
                        setMainAuthor({
                          type: 'existing',
                          existingAuthorId: null,
                          firstName: '',
                          lastName: '',
                          nationality: '',
                          searchTerm: ''
                        });
                        setShowAuthorSuggestions(false);
                      }}
                    >
                      Remove
                    </button>
                  </div>
                )}
              </div>
            ) : (
              <div className={styles.newAuthorSection}>
                <div className={styles.authorRow}>
                  <div className={styles.inputGroup}>
                    <label>First Name *</label>
                    <input 
                      type="text" 
                      value={mainAuthor.firstName} 
                      onChange={(e) => handleMainAuthorChange('firstName', e.target.value)} 
                      placeholder="First name" 
                      className={styles.nameInput}
                    />
                  </div>
                  <div className={styles.inputGroup}>
                    <label>Last Name *</label>
                    <input 
                      type="text" 
                      value={mainAuthor.lastName} 
                      onChange={(e) => handleMainAuthorChange('lastName', e.target.value)} 
                      placeholder="Last name" 
                      className={styles.nameInput}
                    />
                  </div>
                  <div className={styles.inputGroup}>
                    <label>Nationality *</label>
                    <select 
                      value={mainAuthor.nationality} 
                      onChange={(e) => handleMainAuthorChange('nationality', e.target.value)}
                      className={styles.nationalitySelect}
                    >
                      <option value="">Select nationality</option>
                      {nationalities.map(nat => (
                        <option key={nat.code} value={nat.code}>
                          {nat.name}
                        </option>
                      ))}
                    </select>
                  </div>
                </div>
                
              </div>
            )}
          </div>

          {/* Co-authors section */}
          <div className={styles.coAuthorsSection}>
            <button 
              type="button" 
              className={styles.addCoAuthorButton}
              onClick={addCoAuthor}
            >
              Add Co-author
            </button>
            
            {coAuthors.map((coAuthor, index) => (
              <div key={index} className={styles.coAuthorRow}>
                <div className={styles.inputGroup}>
                  <label>Co-author First Name</label>
                  <input 
                    type="text" 
                    value={coAuthor.firstName} 
                    onChange={(e) => updateCoAuthor(index, 'firstName', e.target.value)} 
                    placeholder="First name" 
                    className={styles.nameInput}
                  />
                </div>
                <div className={styles.inputGroup}>
                  <label>Co-author Last Name</label>
                  <input 
                    type="text" 
                    value={coAuthor.lastName} 
                    onChange={(e) => updateCoAuthor(index, 'lastName', e.target.value)} 
                    placeholder="Last name" 
                    className={styles.nameInput}
                  />
                </div>
                <div className={styles.inputGroup}>
                  <label>Nationality</label>
                  <select 
                    value={coAuthor.nationality} 
                    onChange={(e) => updateCoAuthor(index, 'nationality', e.target.value)}
                    className={styles.nationalitySelect}
                  >
                    <option value="">Select nationality</option>
                    {nationalities.map(nat => (
                      <option key={nat.code} value={nat.code}>
                        {nat.name}
                      </option>
                    ))}
                  </select>
                </div>
                <button 
                  type="button" 
                  className={styles.removeCoAuthorButton}
                  onClick={() => removeCoAuthor(index)}
                >
                  Remove
                </button>
              </div>
            ))}
          </div>

          {/* Genre and Adaptation section */}
          <div className={styles.genreSection}>
            <div className={styles.genreRow}>
              <div className={styles.inputGroup}>
                <label>Book Genre</label>
                <select 
                  value={genre} 
                  onChange={(e) => setGenre(e.target.value)}
                  className={styles.genreSelect}
                >
                  <option value="">Select genre</option>
                  {genres.map(genreItem => (
                    <option key={genreItem.code} value={genreItem.code}>
                      {genreItem.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className={styles.adaptationRow}>
                <label>Adapted to Film</label>
                <div className={styles.radioGroup}>
                  <label className={styles.radioLabel}>
                    <input 
                      type="radio" 
                      name="adapted" 
                      value="yes" 
                      checked={isAdapted === true}
                      onChange={() => setIsAdapted(true)} 
                    />
                    Yes
                  </label>
                  <label className={styles.radioLabel}>
                    <input 
                      type="radio" 
                      name="adapted" 
                      value="no" 
                      checked={isAdapted === false}
                      onChange={() => setIsAdapted(false)} 
                    />
                    No
                  </label>
                </div>
              </div>
            </div>
            
            {isAdapted && (
              <div className={styles.filmTitleRow}>
                <div className={styles.inputGroup}>
                  <label>Film Title</label>
                  <input 
                    type="text" 
                    value={filmTitle} 
                    onChange={(e) => setFilmTitle(e.target.value)} 
                    placeholder="Enter film title" 
                  />
                </div>
              </div>
            )}
          </div>

          {/* Description */}
          <div className={styles.descriptionSection}>
            <div className={styles.inputGroupWide}>
              <label>Description</label>
              <textarea 
                value={description} 
                onChange={(e) => setDescription(e.target.value)} 
                placeholder="Write a description of the book..." 
              />
            </div>
          </div>

          {/* ISBN Generation */}
          <div className={styles.isbnSection}>
            <button 
              type="button" 
              className={styles.generateIsbnButton}
              onClick={generateISBN}
            >
              Generate ISBN Code
            </button>
            {isbnCode && (
              <div className={styles.isbnDisplay}>
                <span className={styles.isbnLabel}>ISBN:</span>
                <span className={styles.isbnCode}>{isbnCode}</span>
              </div>
            )}
          </div>

          <div className={styles.actions}>
            <button type="submit" className={styles.primaryButton}>
              {location.state?.editMode ? "Update Book" : "Save Book"}
            </button>
            <button type="button" className={styles.secondaryButton} onClick={() => navigate('/books')}>
              Back to Books
            </button>
          </div>
        </form>

        {message && (
          <div className={styles.greenContainer}>{message}</div>
        )}
        
        {errorMessage && (
          <div className={styles.redContainer}>{errorMessage}</div>
        )}
      </main>
    </div>
  );
};

export default AddBook;

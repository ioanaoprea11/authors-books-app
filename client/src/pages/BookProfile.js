import React, { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import AdministratorSidebar from "../components/AdministratorSidebar";
import styles from '../styles/BookProfile.module.css';

const BookProfile = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [isLoading, setIsLoading] = useState(true);
  const [coverImage, setCoverImage] = useState(null);
  const [coverImagePreview, setCoverImagePreview] = useState(null);
  const [errorMessage, setErrorMessage] = useState('');
  const [greenMessage, setGreenMessage] = useState("");
  const [isEditing, setIsEditing] = useState(false);
  const [showDeleteModal, setShowDeleteModal] = useState(false);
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

  const [authorSuggestions, setAuthorSuggestions] = useState([]);
  const [showAuthorSuggestions, setShowAuthorSuggestions] = useState(false);


  // State pentru editare
  const [editData, setEditData] = useState({
    title: '',
    genre: '',
    isAdapted: false,
    filmTitle: '',
    description: '',
    mainAuthor: {
      type: 'existing',
      existingAuthorId: null,
      firstName: '',
      lastName: '',
      nationality: null,
      searchTerm: ''
    },
    coAuthors: []
  });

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
      setEditData(prev => ({ ...prev, mainAuthor: authorData }));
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

  const handleCoverImageChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      setCoverImage(file);
      setCoverImagePreview(URL.createObjectURL(file));
      console.log('New cover image selected:', file.name);
    } else {
      setCoverImage(null);
      console.log('No cover image selected');
    }
  };

  // Helper functions
  const getGenreName = (genreCode) => {
    const genre = genres.find(g => g.code === genreCode);
    return genre ? genre.name : genreCode;
  };

  const getNationalityName = (nationalityCode) => {
    const nationality = nationalities.find(nat => nat.code === nationalityCode);
    return nationality ? nationality.name : nationalityCode;
  };

  const handleEditProfile = () => {
    setIsEditing(true);
    
    // Find main author (role === 'Author' or role === 0)
    const mainAuthor = bookData.authors.find(author => 
      author.role === 'Author' || author.role === 0
    );

    console.log('Main author:', mainAuthor);
    
    // Find co-authors (role === 'CoAuthor' or role === 1)
    const coAuthors = bookData.authors.filter(author => 
      author.role === 'CoAuthor' || author.role === 1
    );

    setEditData({
      title: bookData.title,
      genre: genres.find(g => g.name === bookData.genre)?.code || bookData.genre,
      isAdapted: bookData.isAdapted,
      filmTitle: bookData.filmTitle || '',
      description: bookData.description || '',
      mainAuthor: {
        type: mainAuthor?.type || 'existing',
        existingAuthorId: mainAuthor?.authorId || null,
        firstName: mainAuthor?.firstName || '',
        lastName: mainAuthor?.lastName || '',
        nationality: mainAuthor?.nationality || null,
        profilePreview: mainAuthor?.profileImage || null,
        searchTerm: mainAuthor?.searchTerm || ''
      },
      coAuthors: coAuthors.map(coAuthor => ({
        existingAuthorId: coAuthor.authorId,
        firstName: coAuthor.firstName,
        lastName: coAuthor.lastName,
        nationality: coAuthor.nationality
      }))
    });
    
    setCoverImage(null);
    console.log('Started editing book');
  };

  const handleCancelEdit = () => {
    setIsEditing(false);
    setErrorMessage('');
    setEditData({
      title: '',
      genre: '',
      isAdapted: false,
      filmTitle: '',
      description: '',
      mainAuthor: {
        type: 'existing',
        existingAuthorId: null,
        firstName: '',
        lastName: '',
        nationality: '',
        searchTerm: ''
      },
      coAuthors: []
    });
    setCoverImage(null);
    setCoverImagePreview(bookData.coverImage);
    console.log('Canceled editing book');
  };

  const handleDeleteBook = () => {
    setShowDeleteModal(true);
  };

  const confirmDeleteBook = async () => {
    try {
      setIsLoading(true);
      setErrorMessage('');
      setShowDeleteModal(false);
      
      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5058/api/books/${bookData.isbn}`, {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
      });

      if (response.ok) {
        setGreenMessage('Book deleted successfully!');
        setTimeout(() => {
          navigate('/books');
        }, 500);
      } else {
        const errorData = await response.json();
        setErrorMessage(errorData.message || 'Failed to delete book');
      }
    } catch (error) {
      console.error('Error deleting book:', error);
      setErrorMessage('Failed to delete book. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const cancelDeleteBook = () => {
    setShowDeleteModal(false);
  };

  const handleSaveEdit = async () => {
    try {
      setIsLoading(true);
      setErrorMessage('');
      
      console.log('Saving book data:', editData);
      
      const formData = new FormData();
      formData.append('title', editData.title);
      formData.append('genre', editData.genre);
      formData.append('isAdapted', editData.isAdapted.toString());
      formData.append('filmTitle', editData.filmTitle);
      formData.append('description', editData.description);
      

      if (editData.mainAuthor.type === 'existing') {
        if (editData.mainAuthor.existingAuthorId) {
          formData.append('mainAuthorExistingId', editData.mainAuthor.existingAuthorId.toString());
        }
        else {
          setErrorMessage('Main author is necessary!');
          return;
        }
        formData.append('mainAuthorFirstName', editData.mainAuthor.firstName);
        formData.append('mainAuthorLastName', editData.mainAuthor.lastName);
        formData.append('mainAuthorNationality', editData.mainAuthor.nationality);
      } else {
        if(editData.mainAuthor.firstName && editData.mainAuthor.lastName && editData.mainAuthor.nationality) {  //TODO: check if nationality is not null
          formData.append('mainAuthorFirstName', editData.mainAuthor.firstName);
          formData.append('mainAuthorLastName', editData.mainAuthor.lastName);
          formData.append('mainAuthorNationality', editData.mainAuthor.nationality);
        }
        else {
          setErrorMessage('Main author is necessary! (First name, last name and nationality are required)');
          return;
        }
      }
      
      // Co-authors - trimite ca liste separate
      editData.coAuthors.forEach((coAuthor, index) => {
        if (coAuthor.existingAuthorId) {
          formData.append(`coAuthorsExistingId`, coAuthor.existingAuthorId.toString());
        }
        formData.append(`coAuthorsFirstName`, coAuthor.firstName);
        formData.append(`coAuthorsLastName`, coAuthor.lastName);
        formData.append(`coAuthorsNationality`, coAuthor.nationality);
      });
      
      // Handle cover image
      if (coverImage && coverImage instanceof File) {
        formData.append('coverImage', coverImage);
        console.log('Adding cover image to FormData:', coverImage.name);
      }

      console.log('FormData contents:');
      for (let [key, value] of formData.entries()) {
        console.log(key, value);
      }

      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5058/api/books/update/${isbn}`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
        },
        body: formData
      });

      console.log('Response status:', response.status);

      if (response.ok) {
        const updatedBook = await response.json();
        console.log('Updated book data from server:', updatedBook);
        
        // Update local state with new data
        setBookData(prev => ({
          ...prev,
          title: editData.title,
          genre: editData.genre,
          isAdapted: editData.isAdapted,
          filmTitle: editData.filmTitle,
          description: editData.description,
          coverImage: updatedBook.coverImage,
          authors: updatedBook.authors
        }));
        
        // Update preview if there's a new image
        if (updatedBook.coverImage) {
          setCoverImagePreview(updatedBook.coverImage);
        }
        
        setIsEditing(false);
        setCoverImage(null);
        setGreenMessage("Book updated successfully!");
        setTimeout(() => setGreenMessage(""), 3000);
      } else {
        const errorData = await response.json();
        console.error('Error response:', errorData);
        setErrorMessage(errorData.message || 'Failed to update book');
      }
    } catch (error) {
      console.error('Error updating book:', error);
      setErrorMessage('An error occurred while updating the book');
    } finally {
      setIsLoading(false);
    }
  };

  const handleInputChange = (field, value) => {
    setEditData(prev => ({
      ...prev,
      [field]: value
    }));
  };

  const handleMainAuthorChange = (field, value) => {
    setEditData(prev => ({
      ...prev,
      mainAuthor: {
        ...prev.mainAuthor,
        [field]: value
      }
    }));
  };

  const handleCoAuthorChange = (index, field, value) => {
    setEditData(prev => ({
      ...prev,
      coAuthors: prev.coAuthors.map((coAuthor, i) => 
        i === index ? { ...coAuthor, [field]: value } : coAuthor
      )
    }));
  };

  const addCoAuthor = () => {
    setEditData(prev => ({
      ...prev,
      coAuthors: [...prev.coAuthors, {
        existingAuthorId: null,
        firstName: '',
        lastName: '',
        nationality: ''
      }]
    }));
  };

  const removeCoAuthor = (index) => {
    setEditData(prev => ({
      ...prev,
      coAuthors: prev.coAuthors.filter((_, i) => i !== index)
    }));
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

        if (bookData.coverImage) {
          setCoverImagePreview(bookData.coverImage);
        }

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

  useEffect(() => {
    if (greenMessage) {
      const timer = setTimeout(() => {
        setGreenMessage("");
      }, 5000);
      return () => clearTimeout(timer);
    }
  }, [greenMessage]);

  return (
    <div className={styles.bookProfilePage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar}/>
      <div className={sidebarOpen ? styles.profileContentOpen : styles.profileContentClosed}>
        <h2>Book Profile</h2>

        <div className={styles.coverImageSection}>
          {coverImagePreview ? (
            <img src={coverImagePreview} alt="Book Cover" className={styles.coverImage} />
          ) : (
            <div className={styles.placeholderCover}>
              📖
            </div>
          )}
          {isEditing && (
            <label className={styles.coverUploadButton}>
              Upload Cover
              <input type="file" accept="image/*" onChange={handleCoverImageChange} />
            </label>
          )}
        </div>

        <div className={styles.bookInfo}>
          {/* Title */}
          <div className={styles.titleSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>Title:</span>
              {isEditing ? (
                <input
                  type="text"
                  value={editData.title}
                  onChange={(e) => handleInputChange('title', e.target.value)}
                  className={styles.titleInput}
                  placeholder="Book Title"
                />
              ) : (
                <h3 className={styles.bookTitle}>{bookData.title}</h3>
              )}
            </div>
          </div>
          
          {/* Authors */}

          {isEditing && (
            <div className={styles.authorSection2}>
              <div className={styles.authorLabel}>Main Author</div>
              
              {/* Author type selection */}
              <div className={styles.authorTypeSelection}>
                <label className={styles.radioLabel}>
                  <input 
                    type="radio" 
                    name="mainAuthorType" 
                    value="existing" 
                    checked={editData.mainAuthor.type === 'existing'}
                    onChange={() => setEditData(prev => ({ ...prev, mainAuthor: { ...prev.mainAuthor, type: 'existing' } }))}
                  />
                  Select Existing Author
                </label>
                <label className={styles.radioLabel}>
                  <input 
                    type="radio" 
                    name="mainAuthorType" 
                    value="new" 
                    checked={editData.mainAuthor.type === 'new'}
                    onChange={() => setEditData(prev => ({ ...prev, mainAuthor: { ...prev.mainAuthor, type: 'new' } }))}
                  />
                  Add New Author
                </label>
              </div>

              {editData.mainAuthor.type === 'existing' ? (
                <div className={styles.existingAuthorSection}>
                  <div className={styles.inputGroup}>
                    <label>Search Author</label>
                    <input 
                      type="text" 
                      value={editData.mainAuthor.searchTerm || ''}
                      onChange={(e) => {
                        const searchTerm = e.target.value;
                        setEditData(prev => ({ ...prev, mainAuthor: { ...prev.mainAuthor, searchTerm } }));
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
                  {editData.mainAuthor.existingAuthorId && (
                    <div className={styles.selectedAuthor}>
                      <div className={styles.authorPreview}>
                        {editData.mainAuthor.profilePreview && (
                          <img src={editData.mainAuthor.profilePreview} alt="Author" className={styles.authorImage} />
                        )}
                        <div className={styles.authorDetails}>
                          <strong>{editData.mainAuthor.firstName} {editData.mainAuthor.lastName}</strong>
                          <span>{getNationalityName(editData.mainAuthor.nationality)}</span>
                        </div>
                      </div>
                      <button 
                        type="button" 
                        className={styles.removeSelectedAuthorButton}
                        onClick={() => {
                          setEditData(prev => ({ ...prev, mainAuthor: { ...prev.mainAuthor, type: 'existing', existingAuthorId: null, firstName: '', lastName: '', nationality: '', searchTerm: '' } }));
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
                        value={editData.mainAuthor.firstName} 
                        onChange={(e) => handleMainAuthorChange('firstName', e.target.value)} 
                        placeholder="First name" 
                        className={styles.nameInput}
                      />
                    </div>
                    <div className={styles.inputGroup}>
                      <label>Last Name *</label>
                      <input 
                        type="text" 
                        value={editData.mainAuthor.lastName} 
                        onChange={(e) => handleMainAuthorChange('lastName', e.target.value)} 
                        placeholder="Last name" 
                        className={styles.nameInput}
                      />
                    </div>
                    <div className={styles.inputGroup}>
                      <label>Nationality *</label>
                      <select 
                        value={editData.mainAuthor.nationality} 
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
          )}

          <div className={styles.authorsSection}>
            {/* Main Author */}
            {!isEditing && (
              <div className={styles.authorGroup}>
                <div className={styles.authorLabel} style={{textAlign: 'center'}}>Author</div>
                  <div className={styles.authorName}>
                    {bookData.authors.find(author => author.role === 'Author' || author.role === 0)?.firstName} {bookData.authors.find(author => author.role === 'Author' || author.role === 0)?.lastName}
                  </div>
              </div>
            )}

            {/* Co-authors */}
            {isEditing ? (
              <div className={styles.coAuthorsGroup}>
                <div className={styles.coAuthorsHeader}>
                  <span className={styles.coAuthorsLabel}>Co-authors</span>
                  <button type="button" onClick={addCoAuthor} className={styles.addCoAuthorButton}>
                    + Add Co-author
                  </button>
                </div>
                {editData.coAuthors.map((coAuthor, index) => (
                  <div key={index} className={styles.coAuthorInputs}>
                    <input
                      type="text"
                      value={coAuthor.firstName}
                      onChange={(e) => handleCoAuthorChange(index, 'firstName', e.target.value)}
                      className={styles.authorInput}
                      placeholder="First Name"
                    />
                    <input
                      type="text"
                      value={coAuthor.lastName}
                      onChange={(e) => handleCoAuthorChange(index, 'lastName', e.target.value)}
                      className={styles.authorInput}
                      placeholder="Last Name"
                    />
                    <select
                      value={coAuthor.nationality || ''}
                      onChange={(e) => handleCoAuthorChange(index, 'nationality', e.target.value)}
                      className={styles.nationalitySelect}
                    >
                      <option value="">Select nationality</option>
                      {nationalities.map(nat => (
                        <option key={nat.code} value={nat.code}>
                          {nat.name}
                        </option>
                      ))}
                    </select>
                    <button type="button" onClick={() => removeCoAuthor(index)} className={styles.removeCoAuthorButton}>
                      ×
                    </button>
                  </div>
                ))}
              </div>
            ) : (
              bookData.authors.filter(author => author.role === 'CoAuthor' || author.role === 1).length > 0 && (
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
              )
            )}
          </div>

          {/* Genre */}
          {!isEditing ? (
            <div className={styles.genreSection}>
              <div className={styles.detailRow}>
                <span className={styles.label}>Genre:&nbsp;</span>
                  <span className={styles.genreValue}>{getGenreName(bookData.genre)}</span>
              </div>
            </div>
          ) : (
            <div className={styles.genreSection2}>
              <div className={styles.genreRow}>
                <div className={styles.inputGroup}>
                  <label>Book Genre</label>
                  <select 
                    value={editData.genre} 
                    onChange={(e) => handleInputChange('genre', e.target.value)}
                    className={styles.genreSelect}
                  >
                    <option value="">Select genre</option>
                    {genres.map(genre => (
                    <option key={genre.code} value={genre.code}>
                      {genre.name}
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
                        checked={editData.isAdapted === true}
                        onChange={() => handleInputChange('isAdapted', true)} 
                      />
                      Yes
                    </label>
                    <label className={styles.radioLabel}>
                      <input 
                        type="radio" 
                        name="adapted" 
                        value="no" 
                        checked={editData.isAdapted === false}
                        onChange={() => handleInputChange('isAdapted', false)} 
                      />
                      No
                    </label>
                  </div>
                </div>
              </div>
              
              {editData.isAdapted && (
                <div className={styles.filmTitleRow}>
                  <div className={styles.inputGroup}>
                    <label>Film Title</label>
                    <input 
                      type="text" 
                      value={editData.filmTitle} 
                      onChange={(e) => handleInputChange('filmTitle', e.target.value)} 
                      placeholder="Enter film title" 
                    />
                  </div>
                </div>
              )}
            </div>
          )}

          {/* Film Adaptation */}
          {!isEditing && (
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
          )}

          {/* Description */}
          <div className={styles.descriptionSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>Description:</span>
              {isEditing ? (
                <textarea
                  value={editData.description}
                  onChange={(e) => handleInputChange('description', e.target.value)}
                  className={styles.descriptionTextarea}
                  placeholder="Book description..."
                />
              ) : (
                <p className={styles.descriptionValue}>{bookData.description}</p>
              )}
            </div>
          </div>

          {/* ISBN - READ ONLY */}
          <div className={styles.isbnSection}>
            <div className={styles.detailRow}>
              <span className={styles.label}>ISBN Code:&nbsp;</span>
              <span className={styles.isbnValue}>{bookData.isbn}</span>
            </div>
          </div>

          {/* Actions */}
          <div className={styles.actions}>
            {isEditing ? (
              <>
                <button onClick={handleSaveEdit} className={styles.saveButton}>
                  Save Changes
                </button>
                <button onClick={handleCancelEdit} className={styles.cancelButton}>
                  Cancel
                </button>
              </>
            ) : (
              <>
                <button onClick={handleEditProfile} className={styles.editButton}>
                  Edit Book
                </button>
                <button onClick={handleDeleteBook} className={styles.deleteButton}>
                  Delete Book
                </button>
              </>
            )}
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

        {greenMessage && (
          <div className={styles.greenContainer}>
            {greenMessage}
          </div>
        )}

        {/* Delete Confirmation Modal */}
        {showDeleteModal && (
          <div className={styles.modalOverlay}>
            <div className={styles.modalContent}>
              <div className={styles.modalHeader}>
                <h3>Delete Book</h3>
              </div>
              <div className={styles.modalBody}>
                <p>Are you sure you want to delete <strong>{bookData.title}</strong>?</p>
                <p className={styles.warningText}>This action cannot be undone. The book and its cover image will be permanently deleted.</p>
              </div>
              <div className={styles.modalActions}>
                <button 
                  onClick={cancelDeleteBook} 
                  className={styles.cancelModalButton}
                >
                  No, Cancel
                </button>
                <button 
                  onClick={confirmDeleteBook} 
                  className={styles.confirmDeleteButton}
                >
                  Yes, Delete
                </button>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default BookProfile;


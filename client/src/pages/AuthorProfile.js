import React, { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import AdministratorSidebar from "../components/AdministratorSidebar";
import styles from '../styles/AuthorProfile.module.css';

const AuthorProfile = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [isLoading, setIsLoading] = useState(true);
  const [profilePic, setProfilePic] = useState(null);
  const [profilePicPreview, setProfilePicPreview] = useState(null);
  const [errorMessage, setErrorMessage] = useState('');
  const [greenMessage, setGreenMessage] = useState("");
  const [isEditing, setIsEditing] = useState(false);
  const [nationalities, setNationalities] = useState([]);
  const [genres, setGenres] = useState([]);
  const [showDeleteModal, setShowDeleteModal] = useState(false);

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

  // State pentru editare
  const [editData, setEditData] = useState({
    firstName: '',
    lastName: '',
    nationality: '',
    description: ''
  });

  const handleProfilePicChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      setProfilePic(file);
      setProfilePicPreview(URL.createObjectURL(file));
      console.log('New image selected:', file.name);
    } else {
      // Reset if no file selected
      setProfilePic(null);
      console.log('No image selected');
    }
  };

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

  const handleEditProfile = () => {
    setIsEditing(true);
    setEditData({
      firstName: authorData.firstName,
      lastName: authorData.lastName,
      nationality: authorData.nationality,
      description: authorData.description
    });
    // Reset profile pic when starting edit
    setProfilePic(null);
    console.log('Started editing - reset profile pic');
  };

  const handleCancelEdit = () => {
    setIsEditing(false);
    setEditData({
      firstName: '',
      lastName: '',
      nationality: '',
      description: ''
    });
    // Reset profile pic when canceling edit
    setProfilePic(null);
    setProfilePicPreview(authorData.profileImage);
    console.log('Canceled editing - reset profile pic');
  };

  const handleSaveEdit = async () => {
    try {
      setIsLoading(true);
      
      console.log('Saving author data:', editData);
      
    const formData = new FormData();
    formData.append('firstName', editData.firstName);
    formData.append('lastName', editData.lastName);
    formData.append('nationality', editData.nationality);
    formData.append('description', editData.description);
    
    // Handle image upload or removal
    if (profilePic && profilePic instanceof File) {
      formData.append('profileImage', profilePic);
      formData.append('removeImage', 'false');
      console.log('Adding profile image to FormData:', profilePic.name);
    } else {
      // No new image selected - check if we should remove existing image
      formData.append('removeImage', 'false'); // Keep existing image
      console.log('No new profile image selected, keeping existing image');
    }

      console.log('FormData contents:');
      for (let [key, value] of formData.entries()) {
        console.log(key, value);
      }

      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5058/api/authors/update/${id}`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`
        },
        body: formData
      });

      console.log('Response status:', response.status);
      console.log('Response ok:', response.ok);

      if (response.ok) {
        const updatedAuthor = await response.json();
        console.log('Updated author data from server:', updatedAuthor);
        
        // Update local state with new data
        setAuthorData(prev => ({
          ...prev,
          firstName: editData.firstName,
          lastName: editData.lastName,
          nationality: editData.nationality,
          description: editData.description,
          profileImage: updatedAuthor.profileImage
        }));
        
        // Update preview if there's a new image
        if (updatedAuthor.profileImage) {
          setProfilePicPreview(updatedAuthor.profileImage);
        }
        
        setIsEditing(false);
        setProfilePic(null); // Reset profile pic after successful save
        setGreenMessage("Profile updated successfully!");
        setTimeout(() => setGreenMessage(""), 3000);
      } else {
        const errorData = await response.json();
        console.error('Error response:', errorData);
        setErrorMessage(errorData.message || 'Failed to update profile');
      }
    } catch (error) {
      console.error('Error updating profile:', error);
      setErrorMessage('An error occurred while updating the profile');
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

  const handleAddBook = () => {
    navigate('/books/add');
  };

  const handleDeleteAuthor = () => {
    setShowDeleteModal(true);
  };

  const confirmDeleteAuthor = async () => {
    try {
      setIsLoading(true);
      setErrorMessage('');
      setShowDeleteModal(false);
      
      const token = localStorage.getItem('token');
      const response = await fetch(`http://localhost:5058/api/authors/${authorData.authorId}`, {
        method: 'DELETE',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token}`
        },
      });

      if (response.ok) {
        setGreenMessage('Author deleted successfully!');
        setTimeout(() => {
          navigate('/authors');
        }, 500);
      } else {
        const errorData = await response.json();
        setErrorMessage(errorData.message || 'Failed to delete author');
      }
    } catch (error) {
      console.error('Error deleting author:', error);
      setErrorMessage('An error occurred while deleting the author');
    } finally {
      setIsLoading(false);
    }
  };

  const cancelDeleteAuthor = () => {
    setShowDeleteModal(false);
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

        if (authorData.profileImage) {
          setProfilePicPreview(authorData.profileImage);
        }

        setNationalities(nationalitiesData || []);
        setGenres(genresData || []);
        
        // Track the author view
        trackAuthorView(id);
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

  useEffect(() => {
    if (greenMessage) {
      const timer = setTimeout(() => {
        setGreenMessage("");
      }, 5000);
      return () => clearTimeout(timer);
    }
  }, [greenMessage]);

  return (
    <div className={styles.profilePage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar}/>
      <div className={sidebarOpen ? styles.profileContentOpen : styles.profileContentClosed}>
        <h2>Author Profile</h2>

        <div className={styles.uploadProfilePic}>
          {profilePicPreview ? (
            <img src={profilePicPreview} alt="Profile" className={styles.profileImage} />
          ) : (
            <div className={styles.placeholderPic}>
              {authorData.firstName?.charAt(0) || '?'}{authorData.lastName?.charAt(0) || ''}
            </div>
          )}
          {isEditing && (
            <label className={styles.profileUploadButton}>
              Upload Image
              <input type="file" accept="image/*" onChange={handleProfilePicChange} />
            </label>
          )}
        </div>

        <div className={styles.profileForm}>
          <div className={styles.authorInfo}>
            <div className={styles.nameSection}>
              <div className={styles.detailRow}>
                <span className={styles.label}>First Name:</span>
                {isEditing ? (
                  <input
                    type="text"
                    value={editData.firstName}
                    onChange={(e) => handleInputChange('firstName', e.target.value)}
                    className={styles.nameInput}
                    placeholder="First Name"
                  />
                ) : (
                  <span className={styles.value}>{authorData.firstName}</span>
                )}
              </div>

              <div className={styles.detailRow}>
                <span className={styles.label}>Last Name:</span>
                {isEditing ? (
                  <input
                    type="text"
                    value={editData.lastName}
                    onChange={(e) => handleInputChange('lastName', e.target.value)}
                    className={styles.nameInput}
                    placeholder="Last Name"
                  />
                ) : (
                  <span className={styles.value}>{authorData.lastName}</span>
                )}
              </div>
            </div>

            <div className={styles.authorDetails}>
              <div className={styles.detailRow}>
                <span className={styles.label}>Nationality:</span>
                {isEditing ? (
                  <select
                    className={styles.nationalitySelect}
                    value={editData.nationality}
                    onChange={(e) => handleInputChange('nationality', e.target.value)}
                  >
                    <option value="">Select nationality</option>
                    {nationalities.map(nat => (
                      <option key={nat.code} value={nat.code}>
                        {nat.name}
                      </option>
                    ))}
                  </select>
                ) : (
                  <span className={styles.value}>{getNationalityName(authorData.nationality)}</span>
                )}
              </div>

              <div className={styles.descriptionSection}>
                <span className={styles.label}>Description:</span>
                {isEditing ? (
                  <textarea
                    value={editData.description}
                    onChange={(e) => handleInputChange('description', e.target.value)}
                    className={styles.descriptionTextarea}
                    placeholder="Author description..."
                  />
                ) : (
                  <p className={styles.description}>{authorData.description}</p>
                )}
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
                  Edit Profile
                </button>
                <button onClick={handleAddBook} className={styles.addBookButton}>
                  Add a Book
                </button>
                <button onClick={handleDeleteAuthor} className={styles.deleteButton}>
                  Delete Author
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
                <h3>Delete Author</h3>
              </div>
              <div className={styles.modalBody}>
                <p>Are you sure you want to delete <strong>{authorData.firstName} {authorData.lastName}</strong>?</p>
                <p className={styles.warningText}>This will also delete all books where this author is the main author.</p>
              </div>
              <div className={styles.modalActions}>
                <button 
                  onClick={cancelDeleteAuthor} 
                  className={styles.cancelModalButton}
                >
                  No, Cancel
                </button>
                <button 
                  onClick={confirmDeleteAuthor} 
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

export default AuthorProfile;

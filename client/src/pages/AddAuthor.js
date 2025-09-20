import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import AdministratorSidebar from "../components/AdministratorSidebar";
import styles from '../styles/AddAuthor.module.css';

const AddAuthor = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);

  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [nationality, setNationality] = useState("");
  const [description, setDescription] = useState("");
  const [profilePic, setProfilePic] = useState(null);
  const [profilePreview, setProfilePreview] = useState(null);
  const [isLoading, setIsLoading] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");
  const [successMessage, setSuccessMessage] = useState("");
  const [nationalities, setNationalities] = useState([]);

  const navigate = useNavigate();

  // Fetch nationalities from API
  useEffect(() => {
    const fetchNationalities = async () => {
      try {
        const response = await fetch('http://localhost:5058/api/nationalities');
        const data = await response.json();
        if (response.ok) {
          setNationalities(data);
        }
      } catch (error) {
        console.error('Error fetching nationalities:', error);
        setErrorMessage('Failed to load nationalities');
      }
    };

    fetchNationalities();
  }, []);

  const onImageChange = (e) => {
    const file = e.target.files?.[0];
    if (file) {
      setProfilePic(file);
      setProfilePreview(URL.createObjectURL(file));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    // Validation
    if (!firstName.trim()) {
      setErrorMessage("First name is required!");
      return;
    }
    if (!lastName.trim()) {
      setErrorMessage("Last name is required!");
      return;
    }
    if (!nationality) {
      setErrorMessage("Nationality is required!");
      return;
    }
    if (!description.trim()) {
      setErrorMessage("Description is required!");
      return;
    }

    setIsLoading(true);
    setErrorMessage("");
    setSuccessMessage("");

    try {
      const formData = new FormData();
      formData.append('firstName', firstName.trim());
      formData.append('lastName', lastName.trim());
      formData.append('nationality', nationality);
      formData.append('description', description.trim());
      if (profilePic) {
        formData.append('profileImage', profilePic);
      }

      const token = localStorage.getItem('token');
      const response = await fetch('http://localhost:5058/api/authors', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`
        },
        body: formData
      });

      const data = await response.json();

      if (!response.ok) {
        setErrorMessage(data.message || 'Failed to create author');
      } else {
        setSuccessMessage('Author created successfully!');
        // Reset form
        setFirstName("");
        setLastName("");
        setNationality("");
        setDescription("");
        setProfilePic(null);
        setProfilePreview(null);
        // Navigate to authors list after 2 seconds
        setTimeout(() => {
          navigate('/authors');
        }, 2000);
      }
    } catch (error) {
      console.error('Error creating author:', error);
      setErrorMessage('An error occurred while creating the author');
    } finally {
      setIsLoading(false);
    }
  };

  // Auto-hide success message
  useEffect(() => {
    if (successMessage) {
      const timer = setTimeout(() => {
        setSuccessMessage("");
      }, 5000);
      return () => clearTimeout(timer);
    }
  }, [successMessage]);

  return (
    <div className={styles.addAuthorPage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <main className={sidebarOpen ? styles.pageContentOpen : styles.pageContentClosed}>
        <h1 className={styles.title}>Add an author</h1>

        <div className={styles.uploadProfilePic}>
          {profilePreview ? (
            <img src={profilePreview} alt="Profile" className={styles.profileImage} />
          ) : (
            <div className={styles.placeholderPic}>Profile Picture</div>
          )}
          <label className={styles.profileUploadButton}>
            Upload Image
            <input type="file" accept="image/*" onChange={onImageChange} />
          </label>
        </div>

        <form className={styles.form} onSubmit={handleSubmit}>
          <div className={styles.row3}>
            <div className={styles.inputGroup}>
              <label>First name</label>
              <input type="text" value={firstName} onChange={(e)=>setFirstName(e.target.value)} placeholder="First name" />
            </div>
            <div className={styles.inputGroup}>
              <label>Last name</label>
              <input type="text" value={lastName} onChange={(e)=>setLastName(e.target.value)} placeholder="Last name" />
            </div>
            <div className={styles.inputGroup}>
              <label>Nationality</label>
              <select
                className={styles.nationalitySelect}
                value={nationality}
                onChange={(e) => setNationality(e.target.value)}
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

          <div className={styles.inputGroupWide}>
            <label>Description</label>
            <textarea value={description} onChange={(e)=>setDescription(e.target.value)} placeholder="Write a short description..." />
          </div>

          <div className={styles.actions}>
            <button type="submit" className={styles.primaryButton}>Save Changes</button>
            <button type="button" className={styles.secondaryButton} onClick={()=>navigate('/books/add')}>Add a book</button>
          </div>
        </form>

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

        {successMessage && (
          <div className={styles.greenContainer}>
            {successMessage}
          </div>
        )}
      </main>
    </div>
  );
};

export default AddAuthor;









import React, { useState, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useNavigate } from 'react-router-dom';
import styles from '../styles/Settings.module.css';
import AdministratorSidebar from '../components/AdministratorSidebar';

const Settings = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const [errorMessage, setErrorMessage] = useState("");
  const [greenMessage, setGreenMessage] = useState("");
  const [isLoading, setIsLoading] = useState(false);
  const [safeDelete, setSafeDelete] = useState(false);
  const location = useLocation();

  const navigate = useNavigate();
  
  // Get user data from localStorage (same as AdministratorDashboard)
  const getUserData = () => {
    const userData = localStorage.getItem("user");
    return userData ? JSON.parse(userData) : null;
  };

  // Get auth token from localStorage
  const getAuthToken = () => {
    return localStorage.getItem('token');
  };

  const [userProfile, setUserProfile] = useState(null);
  const [profileImage, setProfileImage] = useState(null);
  const [profileImagePreview, setProfileImagePreview] = useState("");
  const [existingProfilePic, setExistingProfilePic] = useState(null);

  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");

  const [showPasswordFields, setShowPasswordFields] = useState(false);
  const [oldPassword, setOldPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');

  // Load user data from localStorage first, then fetch profile from API
  const loadUserData = () => {
    const user = getUserData();
    if (user) {
      setUserProfile(user);
      setFirstName(user.firstName || "");
      setLastName(user.lastName || "");
      setEmail(user.email || "");
      setProfileImagePreview(""); // Will be loaded from API if available
      setExistingProfilePic(null);
    } else {
      setErrorMessage("Please log in to view your profile");
    }
  };

  // Fetch user profile from API (optional - for additional data like profile image)
  const fetchUserProfile = async () => {
    try {
      const token = getAuthToken();
      if (!token) {
        console.log("No token available, using localStorage data only");
        return;
      }

      const response = await fetch('http://localhost:5058/api/auth/profile', {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });

      if (response.ok) {
        const profile = await response.json();
        setUserProfile(profile);
        setFirstName(profile.firstName);
        setLastName(profile.lastName);
        setEmail(profile.email);
        setProfileImagePreview(profile.profileImage || "");
        setExistingProfilePic(profile.profileImage);
      } else {
        console.log("Failed to fetch profile from API, using localStorage data");
      }
    } catch (error) {
      console.error('Error fetching profile:', error);
      console.log("Using localStorage data instead");
    }
  };

  useEffect(() => {
    const user = getUserData();
    if (!user) {
      navigate('/login');
      return;
    }
    
    // Load data from localStorage first
    loadUserData();
    
    // Then try to fetch additional data from API
    fetchUserProfile();
  }, [navigate]);

  const handleProfileImageChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      setProfileImage(file);
      setProfileImagePreview(URL.createObjectURL(file));
    }
  };

  const handleSave = async () => {
    setIsLoading(true);
    if (!firstName.trim()) {
      setErrorMessage("First name is a required field!");
      setIsLoading(false);
      return;
    }
    if (!lastName.trim()) {
      setErrorMessage("Last name is a required field!");
      setIsLoading(false);
      return;
    }
    if (!email.trim()) {
      setErrorMessage("Email is a required field!");
      setIsLoading(false);
      return;
    }

    setErrorMessage("");

    try {
      const token = getAuthToken();
      if (!token) {
        setErrorMessage("Please log in to update your profile");
        setIsLoading(false);
        return;
      }

      const formData = new FormData();
      formData.append('firstName', firstName);
      formData.append('lastName', lastName);
      formData.append('email', email);
      
      if (profileImage) {
        formData.append('profileImage', profileImage);
      }

      console.log('Sending profile update:', {
        firstName,
        lastName,
        email,
        hasImage: !!profileImage
      });

      const response = await fetch('http://localhost:5058/api/auth/profile', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`
        },
        body: formData
      });

      console.log('Response status:', response.status);
      console.log('Response ok:', response.ok);

      if (response.ok) {
        const result = await response.json();
        console.log('Success response:', result);
        setGreenMessage("Profile updated successfully!");
        
        // Update localStorage with new data
        const updatedUser = {
          ...getUserData(),
          firstName: firstName,
          lastName: lastName,
          email: email
        };
        localStorage.setItem("user", JSON.stringify(updatedUser));
        
        
        // Reset form
        fetchUserProfile();
        setProfileImage(null);
        setProfileImagePreview(existingProfilePic || "");
      } else {
        const errorText = await response.text();
        console.log('Error response:', errorText);
        try {
          const error = JSON.parse(errorText);
          setErrorMessage(error.message || "Failed to update profile");
        } catch {
          setErrorMessage(errorText || "Failed to update profile");
        }
      }
    } catch (error) {
      console.error('Error updating profile:', error);
      setErrorMessage("Failed to update profile");
    } finally {
      setIsLoading(false);
    }
  };

  const handleDeleteAccount = async () => {
    setSafeDelete(false);
    setIsLoading(true);
    
    try {
      const token = getAuthToken();
      if (!token) {
        setErrorMessage("Please log in to delete your account");
        setIsLoading(false);
        return;
      }

      const response = await fetch('http://localhost:5058/api/auth/profile', {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });

      if (response.ok) {
        setGreenMessage("Account deleted successfully!");
        
        // Clear localStorage and redirect to login
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        
        setTimeout(() => {
          navigate('/login');
        }, 2000);
      } else {
        const error = await response.json();
        setErrorMessage(error.message || "Failed to delete account");
      }
    } catch (error) {
      console.error('Error deleting account:', error);
      setErrorMessage("Failed to delete account");
    } finally {
      setIsLoading(false);
    }
  };

  const handlePasswordChange = async () => {
    setIsLoading(true);
    if (!oldPassword.trim()) {
      setErrorMessage("Old Password is a required field!");
      setIsLoading(false);
      return;
    }
    if (!newPassword.trim()) {
      setErrorMessage("New Password is a required field!");
      setIsLoading(false);
      return;
    }
    if (newPassword.length < 6) {
      setErrorMessage("New password must be at least 6 characters long!");
      setIsLoading(false);
      return;
    }
    setErrorMessage("");
    
    try {
      const token = getAuthToken();
      if (!token) {
        setErrorMessage("Please log in to change your password");
        setIsLoading(false);
        return;
      }

      const response = await fetch('http://localhost:5058/api/auth/change-password', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          oldPassword: oldPassword,
          newPassword: newPassword
        })
      });

      if (response.ok) {
        setGreenMessage("Password changed successfully!");
        setShowPasswordFields(false);
        setOldPassword("");
        setNewPassword("");
      } else {
        const error = await response.json();
        setErrorMessage(error.message || "Failed to change password");
      }
    } catch (error) {
      console.error('Error changing password:', error);
      setErrorMessage("Failed to change password");
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    if (greenMessage) {
      const timer = setTimeout(() => {
        setGreenMessage("");
      }, 5000);
      return () => clearTimeout(timer);
    }
  }, [greenMessage]);

  return (
    <div className={styles.settingsPage}>
      <AdministratorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      <div className={sidebarOpen ? styles.settingsContentOpen : styles.settingsContentClosed}>
        <h2>Account Settings</h2>
        <div className={styles.profileCard}>
          <div className={styles.uploadSection}>
            {profileImagePreview ? (
              <img src={profileImagePreview} alt="Profile" className={styles.profilePic} />
            ) : (
              <div className={styles.placeholderPic}>Profile Image</div>
            )}
            <label className={styles.uploadButton}>
              Upload Image
              <input type="file" accept="image/*" onChange={handleProfileImageChange} />
            </label>
          </div>

          <div className={styles.inputGroup} style={{ marginTop: '20px', width: '60%' }}>
            <label>First Name</label>
            <input type="text" value={firstName} onChange={(e) => setFirstName(e.target.value)} required/>
          </div>

          <div className={styles.inputGroup} style={{ marginTop: '20px', width: '60%' }}>
            <label>Last Name</label>
            <input type="text" value={lastName} onChange={(e) => setLastName(e.target.value)} required/>
          </div>

          <div className={styles.profileInfoContainer}>
            <div className={styles.inputGroup}>
              <label>Email</label>
              <input type="text" value={email} onChange={(e) => setEmail(e.target.value)} required/>
            </div>
          </div>

          <div className={styles.buttonsContainer}>
            <button className={styles.saveButton} onClick={handleSave}>Save Changes</button>
            <button
              className={styles.togglePasswordButton}
              onClick={() => setShowPasswordFields(prev => !prev)}
            >
              Change Password
            </button>
            <button className={styles.deleteButton} onClick={() => setSafeDelete(true)}>Delete Account</button>
          </div>

          {showPasswordFields && (
            <div className={styles.passwordFieldsStatic}>
              <div className={styles.inputGroup} style={{ position: 'relative', width: '100%' }}>
                <input
                  type="password"
                  placeholder="Enter old password"
                  value={oldPassword}
                  onChange={(e) => setOldPassword(e.target.value)}
                />
              </div>
              <div className={styles.inputGroup} style={{ position: 'relative', width: '100%' }}>
                <input
                  type="password"
                  placeholder="Enter new password"
                  value={newPassword}
                  onChange={(e) => setNewPassword(e.target.value)}
                />
              </div>
              <button className={styles.saveButton} onClick={handlePasswordChange}>Update Password</button>
            </div>
          )}
        </div>

        <div className={styles.errorContainer} style={{display: errorMessage ? 'block' : 'none'}}>
          {errorMessage}
        </div>

        <div className={styles.greenContainer} style={{display: greenMessage ? 'block' : 'none'}}>
          {greenMessage}
        </div>

        {isLoading && (
          <div className={styles.loadingOverlay}>
            <div className={styles.spinner}></div>
          </div>
        )}

        <div className={styles.modalOverlay} style={{display: safeDelete ? 'flex' : 'none'}}>
          <div className={styles.modalContent} >
            <h2>Are you sure you want to delete your account?</h2>
            <div className={styles.modalButtons}>
              <button className={styles.confirmBtn} onClick={handleDeleteAccount}>Yes, delete</button>
              <button className={styles.cancelBtn} onClick={() => setSafeDelete(false)}>Cancel</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Settings;
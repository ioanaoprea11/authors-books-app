import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import styles from "./Sidebar.module.css";

import HomeIcon from "../assets/AdministratorSidebar/home.svg";
import AuthorsIcon from "../assets/AdministratorSidebar/author.svg";
import BooksIcon from "../assets/AdministratorSidebar/books.svg";
import SettingsIcon from "../assets/AdministratorSidebar/settings.svg";
import StatisticsIcon from "../assets/AdministratorSidebar/statistics.svg";
import LogoutIcon from "../assets/AdministratorSidebar/logout.svg";

const AdministratorSidebar = ({ sidebarOpen, toggleSidebar }) => {
  const navigate = useNavigate();
  const [internalOpen, setInternalOpen] = useState(true);

  const isOpen = typeof sidebarOpen === "boolean" ? sidebarOpen : internalOpen;
  const handleToggle = () => {
    if (typeof toggleSidebar === "function") {
      toggleSidebar();
    } else {
      setInternalOpen((prev) => !prev);
    }
  };

  const handleLogout = async () => {
    try {
      const token = localStorage.getItem('token');
      if (token) {
        await fetch('http://localhost:5058/api/auth/logout', {
          method: 'POST',
          headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
          }
        });
      }
    } catch (error) {
      console.log('Logout API call failed:', error);
    } finally {
      localStorage.removeItem('token');
      navigate('/login');
    }
  };

  return (
    <aside className={`${styles.sidebar} ${isOpen ? styles.open : styles.closed}`}>
      <button className={styles.toggleSidebar} onClick={handleToggle}>☰</button>


      <nav className={styles.sidebarNav}>
        <a onClick={() => navigate("/dashboard")}>
          <img src={HomeIcon} alt="Home" className={styles.navIcon} />
          <span>Home</span>
        </a>
        <a onClick={() => navigate("/authors")}>
          <img src={AuthorsIcon} alt="Authors" className={styles.navIcon} />
          <span>Authors</span>
        </a>
        <a onClick={() => navigate("/books")}>
          <img src={BooksIcon} alt="Books" className={styles.navIcon} />
          <span>Books</span>
        </a>
        <a onClick={() => navigate("/statistics")}>
          <img src={StatisticsIcon} alt="Statistics" className={styles.navIcon} />
          <span>Statistics</span>
        </a>
        <a onClick={() => navigate("/settings")}>
          <img src={SettingsIcon} alt="Settings" className={styles.navIcon} />
          <span>Settings</span>
        </a>
        <a onClick={handleLogout}>
          <img src={LogoutIcon} alt="Logout" className={styles.navIcon} />
          <span>Log out</span>
        </a>
      </nav>
    </aside>
  );
};

export default AdministratorSidebar;
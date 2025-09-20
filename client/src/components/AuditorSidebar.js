import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import styles from "./Sidebar.module.css";

import AuthorsIcon from "../assets/AdministratorSidebar/author.svg";
import SettingsIcon from "../assets/AdministratorSidebar/settings.svg";
import UsersIcon from "../assets/AdministratorSidebar/user.svg";
import LogoutIcon from "../assets/AdministratorSidebar/logout.svg";

const AuditorSidebar = ({ sidebarOpen, toggleSidebar }) => {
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
        <a onClick={() => navigate("/auditor-logs")}>
          <img src={UsersIcon} alt="Users" className={styles.navIcon} />
          <span>Users</span>
        </a>
        <a onClick={() => navigate("/auditor-settings")}>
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

export default AuditorSidebar;

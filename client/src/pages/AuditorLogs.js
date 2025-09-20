import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import AuditorSidebar from '../components/AuditorSidebar';
import styles from '../styles/AuditorLogs.module.css';

const AuditorLogs = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const toggleSidebar = () => setSidebarOpen(prev => !prev);
  const navigate = useNavigate();

  // State for logs data
  const [logs, setLogs] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  // State for filters
  const [filters, setFilters] = useState({
    userId: '',
    action: '',
    startDate: '',
    endDate: ''
  });

  // State for pagination
  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalLogs, setTotalLogs] = useState(0);
  const logsPerPage = 20;

  // Available actions for filter dropdown
  const availableActions = [
    'CREATE_AUTHOR',
    'UPDATE_AUTHOR',
    'DELETE_AUTHOR',
    'VIEW_AUTHOR',
    'CREATE_BOOK',
    'UPDATE_BOOK',
    'DELETE_BOOK',
    'VIEW_BOOK',
    'LOGIN',
    'LOGOUT',
    'UPDATE_PROFILE',
    'CHANGE_PASSWORD',
    'DELETE_ACCOUNT',
  ];

  // Available users for filter dropdown
  const [users, setUsers] = useState([]);

  useEffect(() => {
    fetchUsers();
  }, []);

  useEffect(() => {
    fetchLogs();
  }, [currentPage, filters]);


  const fetchUsers = async () => {
    try {
      console.log('Fetching users...');
      
      // Add timeout to prevent hanging
      const controller = new AbortController();
      const timeoutId = setTimeout(() => controller.abort(), 10000); // 10 second timeout
      
      const token = localStorage.getItem('token');
      const response = await fetch('http://localhost:5058/api/auth/users', {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        signal: controller.signal
      });
      
      clearTimeout(timeoutId);
      
      if (response.ok) {
        const usersData = await response.json();
        console.log('Users fetched successfully:', usersData.length);
        setUsers(usersData);
      } else {
        console.error('Failed to fetch users:', response.status);
      }
    } catch (error) {
      if (error.name === 'AbortError') {
        console.error('Users fetch timed out');
      } else {
        console.error('Error fetching users:', error);
      }
    }
  };

  const fetchLogs = async () => {
    try {
      setIsLoading(true);
      
      // Build query parameters
      const params = new URLSearchParams({
        page: currentPage.toString(),
        pageSize: logsPerPage.toString()
      });

      if (filters.userId) params.append('userId', filters.userId);
      if (filters.action) params.append('action', filters.action);
      if (filters.startDate && filters.startDate.trim() !== '') {
        params.append('fromDate', filters.startDate);
      }
      if (filters.endDate && filters.endDate.trim() !== '') {
        params.append('toDate', filters.endDate);
      }

      const url = `http://localhost:5058/api/logs?${params}`;
      
      const response = await fetch(url, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json'
        }
      });

      if (response.ok) {
        const data = await response.json();
        setLogs(data.logs || []);
        setTotalPages(data.totalPages || 1);
        setTotalLogs(data.totalLogs || 0);
        console.log('Logs fetched successfully:', data.logs?.length || 0, 'logs');
      } else {
        const errorText = await response.text();
        console.error('Failed to fetch logs:', response.status, errorText);
        setError(`Failed to fetch logs: ${response.status} ${errorText}`);
      }
    } catch (error) {
      console.error('Error fetching logs:', error);
      setError(`Failed to fetch logs: ${error.message}`);
    } finally {
      setIsLoading(false);
    }
  };

  const handleFilterChange = (field, value) => {
    console.log(`Filter change - ${field}:`, value);
    setFilters(prev => ({
      ...prev,
      [field]: value
    }));
    setCurrentPage(1); // Reset to first page when filters change
  };

  const handleSearch = () => {
    setCurrentPage(1);
    fetchLogs();
  };

  const handleResetFilters = () => {
    setFilters({
      userId: '',
      action: '',
      startDate: '',
      endDate: ''
    });
    setCurrentPage(1);
  };

  const handlePageChange = (newPage) => {
    setCurrentPage(newPage);
  };

  const formatTimestamp = (timestamp) => {
    // Add 3 hours to UTC time to get Romania time
    const date = new Date(timestamp);
    date.setHours(date.getHours() + 3);
    
    return date.toLocaleString('ro-RO', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hour12: false
    });
  };


  return (
    <div className={styles.auditorLogsPage}>
      <AuditorSidebar sidebarOpen={sidebarOpen} toggleSidebar={toggleSidebar} />
      
      <main className={sidebarOpen ? styles.mainContentOpen : styles.mainContentClosed}>
        <div className={styles.header}>
          <h1>User Activity Logs</h1>
          <p>Monitor and search user activities across the system</p>
        </div>

        {/* Filters Section */}
        <div className={styles.filtersSection}>
          <h2>Search & Filter</h2>
          
          <div className={styles.filtersGrid}>
            <div className={styles.filterGroup}>
              <label>User:</label>
              <select 
                value={filters.userId} 
                onChange={(e) => handleFilterChange('userId', e.target.value)}
              >
                <option value="">All Users</option>
                {users.map(user => (
                  <option key={user.userId} value={user.userId}>
                    {user.firstName} {user.lastName}
                  </option>
                ))}
              </select>
            </div>

            <div className={styles.filterGroup}>
              <label>Action:</label>
              <select 
                value={filters.action} 
                onChange={(e) => handleFilterChange('action', e.target.value)}
              >
                <option value="">All Actions</option>
                {availableActions.map(action => (
                  <option key={action} value={action}>
                    {action.replace(/_/g, ' ')}
                  </option>
                ))}
              </select>
            </div>

            <div className={styles.filterGroup}>
              <label>From Date:</label>
              <input 
                type="datetime-local" 
                value={filters.startDate}
                onChange={(e) => handleFilterChange('startDate', e.target.value)}
              />
            </div>

            <div className={styles.filterGroup}>
              <label>To Date:</label>
              <input 
                type="datetime-local" 
                value={filters.endDate}
                onChange={(e) => handleFilterChange('endDate', e.target.value)}
              />
            </div>
          </div>

          <div className={styles.filterActions}>
            <button onClick={handleSearch} className={styles.searchButton}>
              Search
            </button>
            <button onClick={handleResetFilters} className={styles.resetButton}>
              Reset Filters
            </button>
          </div>
        </div>

        {/* Results Section */}
        <div className={styles.resultsSection}>
          <div className={styles.resultsHeader}>
            <h2>Results ({totalLogs} total logs)</h2>
          </div>

          {isLoading ? (
            <div className={styles.loading}>Loading logs...</div>
          ) : error ? (
            <div className={styles.error}>{error}</div>
          ) : logs.length === 0 ? (
            <div className={styles.noResults}>No logs found matching your criteria</div>
          ) : (
            <>
              <div className={styles.tableContainer}>
                <table className={styles.logsTable}>
                  <thead>
                    <tr>
                      <th>User</th>
                      <th>Action</th>
                      <th>Timestamp</th>
                      <th>Details</th>
                    </tr>
                  </thead>
                  <tbody>
                    {logs.map(log => (
                      <tr key={log.id}>
                        <td>{log.user ? `${log.user.firstName} ${log.user.lastName}` : (log.userId ? `User ${log.userId}` : 'Deleted User')}</td>
                        <td className={styles.actionCell}>
                          {log.action.replace(/_/g, ' ')}
                        </td>
                        <td>{formatTimestamp(log.timestamp)}</td>
                        <td className={styles.detailsCell}>
                          {log.details || 'No details available'}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Pagination */}
              {totalPages > 1 && (
                <div className={styles.pagination}>
                  <button 
                    onClick={() => handlePageChange(currentPage - 1)}
                    disabled={currentPage === 1}
                    className={styles.pageButton}
                  >
                    Previous
                  </button>
                  
                  <span className={styles.pageInfo}>
                    Page {currentPage} of {totalPages}
                  </span>
                  
                  <button 
                    onClick={() => handlePageChange(currentPage + 1)}
                    disabled={currentPage === totalPages}
                    className={styles.pageButton}
                  >
                    Next
                  </button>
                </div>
              )}
            </>
          )}
        </div>
      </main>
    </div>
  );
};

export default AuditorLogs;

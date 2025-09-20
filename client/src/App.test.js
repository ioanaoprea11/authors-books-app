import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Login from './pages/Login';
import './App.css';

function App() {
  return (
    < Router >
      <div className="App">
        < Routes >
          <Route path="/" element={<Navigate to="/login" replace />} />
          <Route path="/login" element={<Login />} />
          {/* Adăugăm o rută temporară pentru dashboard */}
          <Route path="/dashboard" element={< div >Dashboard - Coming Soon!</div>} />
          <Route path="/register" element={< div >Register - Coming Soon!</div>} />
        </Routes>
      </div>
    </Router>
  );
}

export default App;

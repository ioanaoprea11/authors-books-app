import React from "react";
import { BrowserRouter as Router, Routes, Route, Navigate } from "react-router-dom";
import Login from "./pages/Login";
import "./App.css";
import CreateUser from "./pages/CreateUser";
import AdministratorSidebar from "./components/AdministratorSidebar.js";
import AdministratorDashboard from "./pages/AdministratorDashboard";
import Authors from "./pages/Authors";
import AddAuthor from "./pages/AddAuthor";
import AuthorProfile from "./pages/AuthorProfile";
import Books from "./pages/Books";
import AddBook from "./pages/AddBook";
import BookProfile from "./pages/BookProfile";
import Statistics from "./pages/Statistics";
import Settings from "./pages/Settings";
// Basic user pages
import BasicDashboard from "./pages/BasicDashboard";
import BasicAuthors from "./pages/BasicAuthors";
import BasicBooks from "./pages/BasicBooks";
import BasicAuthorProfile from "./pages/BasicAuthorProfile";
import BasicBookProfile from "./pages/BasicBookProfile";
import BasicSettings from "./pages/BasicSettings";
// Auditor pages
import AuditorLogs from "./pages/AuditorLogs";
import AuditorSettings from "./pages/AuditorSettings";

function App() {
  return (
    <Router>
      <div className="App">
        <Routes>
          <Route path="/" element={<Navigate to="/login" replace />} />
          <Route path="/login" element={<Login />} />
          <Route path="/createUser" element={<CreateUser />} />
          <Route path="/administratorsidebar" element={<AdministratorSidebar />} />
          <Route path="/dashboard" element={<AdministratorDashboard />} />
          <Route path="/authors" element={<Authors />} />
          <Route path="/authors/add" element={<AddAuthor />} />
          <Route path="/authors/:id" element={<AuthorProfile />} />
          <Route path="/books" element={<Books />} />
          <Route path="/books/add" element={<AddBook />} />
          <Route path="/books/:isbn" element={<BookProfile />} />
          <Route path="/statistics" element={<Statistics />} />
          <Route path="/settings" element={<Settings />} />
          {/* Basic user routes */}
          <Route path="/basic-dashboard" element={<BasicDashboard />} />
          <Route path="/basic-authors" element={<BasicAuthors />} />
          <Route path="/basic-books" element={<BasicBooks />} />
          <Route path="/basic-author-profile/:id" element={<BasicAuthorProfile />} />
          <Route path="/basic-book-profile/:isbn" element={<BasicBookProfile />} />
          <Route path="/basic-settings" element={<BasicSettings />} />
          {/* Auditor routes */}
          <Route path="/auditor-logs" element={<AuditorLogs />} />
          <Route path="/auditor-settings" element={<AuditorSettings />} />
        </Routes>
      </div>
    </Router>
  );
}

export default App;

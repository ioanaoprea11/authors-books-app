import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import styles from "../styles/Login.module.css";

const Login = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    
    try {
      const response = await fetch("http://localhost:5058/api/auth/login", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ email, password }),
      });

      if (!response.ok) {
        const errorData = await response.json();
        setErrorMessage(errorData.message || "Login failed");
        return;
      }

      const data = await response.json();
      
      // Salvează token-ul în localStorage
      localStorage.setItem("token", data.token);
      localStorage.setItem("user", JSON.stringify({
        email: data.email,
        firstName: data.firstName,
        lastName: data.lastName,
        role: data.role
      }));
      
      // Redirect based on user role
      if (data.role === 'Admin') {
        navigate("/dashboard");
      } else if (data.role === 'Auditor') {
        navigate("/auditor-logs");
      } else {
        navigate("/basic-dashboard");
      }
    } catch (err) {
      console.error("Login error:", err);
      setErrorMessage("An error occurred during authentication");
    }
  };

  return (
    <div className={styles.loginPage}>
      <div className={styles.loginCard}>
        <h2 className={styles.loginTitle}>Welcome back!</h2>
        <form onSubmit={handleLogin}>
          <div className={styles.inputGroup}>
            <input
              type="email"
              placeholder="Email"
              className={styles.loginInput}
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>
          <div className={styles.inputGroup}>
            <input
              type={showPassword ? "text" : "password"}
              placeholder="Password"
              className={styles.loginInput}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
            <button
              type="button"
              className={styles.eyeButton}
              onClick={() => setShowPassword(!showPassword)}
            >
              {showPassword ? "Hide" : "Show"}
            </button>
          </div>
          <button type="submit" className={styles.loginButton}>
            Login
          </button>
        </form>
        <hr />
        <p className={styles.registerLink}>
          Don't have an account?{" "}
          <span onClick={() => navigate("/createUser")}>Create Account</span>
        </p>
      </div>

      {errorMessage && (
        <div className={styles.errorContainer}>
          {errorMessage}
        </div>
      )}
    </div>
  );
};

export default Login;

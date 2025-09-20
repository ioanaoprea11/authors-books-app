import React, { useState } from "react";
import Select from 'react-select';
import { useNavigate } from "react-router-dom";
import styles from "../styles/CreateUser.module.css";

const types = [
  {value: "Basic", label: "Basic User"},
  {value: "Admin", label: "Administrator"},
  {value: "Auditor", label: "Auditor"}
]

const CreateUser = () => {
  const [errorMessages, setErrorMessages] = useState("");
  const [email, setEmail] = useState("");
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [password, setPassword] = useState("");
  const [role, setRole] = useState("Basic");
  const [showPassword, setShowPassword] = useState(false);
  const navigate = useNavigate();

  const handleCreate = async (e) => {
    e.preventDefault();
    try {
      const response = await fetch("http://localhost:5058/api/auth/register", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({firstName, lastName, email, password, role}),
      });
  
      const data = await response.json();

      if(!response.ok){
        setErrorMessages(data.message);
      }
      else{
        navigate('/login', {
          state: { message: data.message }
        });
      }
    } catch (err) {
      console.error("Registration error:", err);
      setErrorMessages("An error occurred during registration.");
    }
  };  

  return (
    <div className={styles.registerPage}>
      <div className={styles.registerCard}>
        <h2 className={styles.registerTitle}>Create an account!</h2>
        <form onSubmit={handleCreate}>
          <div className={styles.inputGroup}>
            <input
              type="text"
              placeholder="First Name"
              className={styles.registerInput}
              value={firstName}
              onChange={(e) => setFirstName(e.target.value)}
              required
            />
          </div>
          <div className={styles.inputGroup}>
            <input
              type="text"
              placeholder="Last Name"
              className={styles.registerInput}
              value={lastName}
              onChange={(e) => setLastName(e.target.value)}
              required
            />
          </div>
          <div className={styles.inputGroup}>
            <input
              type="email"
              placeholder="Email"
              className={styles.registerInput}
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>
          <div className={styles.inputGroup}>
            <input
              type={showPassword ? "text" : "password"}
              placeholder="Password"
              className={styles.registerInput}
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
          <div className={styles.inputGroup}>
            <Select
                options={types}
                placeholder="Select user role"
                isClearable
                value={types.find(option => option.value === role)}
                onChange={(selected) => setRole(selected ? selected.value : '')}
                classNamePrefix="customSelect"
                className={styles.customSelect}
              />
          </div>
          <button type="submit" className={styles.registerButton}>
            Register
          </button>
        </form>

      </div>

      <div className={styles.errorContainer} style={{display: errorMessages ? 'block' : 'none'}}>
        {errorMessages}
      </div>
    </div>
  );
};

export default CreateUser;

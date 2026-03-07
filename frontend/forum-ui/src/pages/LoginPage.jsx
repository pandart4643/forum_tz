import React, { useState } from "react";
import { api } from "../api.js";
import { useNavigate } from "react-router-dom";

const LoginPage = ({onLoggedIn}) => {
  const [email, setEmail] = useState("admin@mail.com");
  const [password, setPassword] = useState("admin123");
  const [error, setError] = useState("");
  const nav = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')

    try {
      await api.login({Email: email, Password: password})
      await onLoggedIn?.()
      nav('/')
    } catch (err) {
      setError(err.message || 'Login failed')
    }
  }


  return (
    <div className="card col">
      <h3 style={{ margin: 0 }}>Login</h3>
      <form className="col" onSubmit={handleSubmit}>
        <label>
          <div className="small">Email</div>
          <input value={email} onChange={(e) => setEmail(e.target.value)} />
        </label>

        <label>
          <div className="small">Password</div>
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} />
        </label>

        {error && <div className="error">{error}</div>}

        <button className="primary" type="submit">Sign in</button>
      </form>
    </div>
  )
}
export default LoginPage

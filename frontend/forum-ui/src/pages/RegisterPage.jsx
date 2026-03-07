import React, { useState } from "react";
import { api } from "../api.js";
import { useNavigate } from "react-router-dom";

const RegisterPage = ({onRegistered}) => {
  const [email, setEmail] = useState("");
  const [name, setName] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const nav = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')

    try {
      await api.register({Email: email, Password: password, Name: name})
      await api.login({Email: email, Password: password})
      await onRegistered?.()
      nav('/')
    } catch (err) {
      setError(err.message)
    }
  }


  return (
    <div className="card col">
      <h3 style={{ margin: 0 }}>Register</h3>
      <form className="col" onSubmit={handleSubmit}>
        <label>
          <div className="small">Name</div>
          <input value={name} onChange={(e) => setName(e.target.value)} />
        </label>

        <label>
          <div className="small">Email</div>
          <input value={email} onChange={(e) => setEmail(e.target.value)} />
        </label>

        <label>
          <div className="small">Password</div>
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} />
        </label>

        {error && <div className="error">{error}</div>}

        <button className="primary" type="submit">Create account</button>
      </form>
    </div>
  );
}

export default RegisterPage
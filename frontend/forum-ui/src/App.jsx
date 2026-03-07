import { useCallback, useEffect, useState } from "react";
import { Link, Route, Routes, useNavigate } from "react-router-dom";
import { api, API_BASE_URL } from "./api.js";

import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import TopicsPage from "./pages/TopicsPage";
import TopicPage from "./pages/TopicPage";

const App = () => {
  const [me, setMe] = useState(null);
  const [loadingMe, setLoadingMe] = useState(true);
  const nav = useNavigate();

  const refreshMe = useCallback(async () => {
    try {
      const data = await api.me();
      setMe(data);
    } catch {
      setMe(null);
    } finally {
      setLoadingMe(false);
    }
  }, []);

  useEffect(() => {
    refreshMe();
  }, [refreshMe]);

  const handleLogout = useCallback(async () => {
    await api.logout();
    await refreshMe();
    nav("/login");
  }, [nav, refreshMe]);

  return (
    <div className="container col">
      <header className="row" style={{ justifyContent: "space-between" }}>
        <Link to="/" style={{ textDecoration: "none" }}>
          <h2 style={{ margin: 0 }}>Forum</h2>
        </Link>

        <div className="row">
          {loadingMe ? (
            <span className="small">loading…</span>
          ) : me ? (
            <>
              <span className="small">
                {me.name} ({me.role})
              </span>
              <button onClick={handleLogout}>Logout</button>
            </>
          ) : (
            <>
              <Link to="/login">
                <button>Login</button>
              </Link>
              <Link to="/register">
                <button className="primary">Register</button>
              </Link>
            </>
          )}
        </div>
      </header>

      <Routes>
        <Route path="/" element={<TopicsPage me={me} />} />
        <Route path="/topics/:id" element={<TopicPage me={me} />} />
        <Route path="/login" element={<LoginPage onLoggedIn={refreshMe} />} />
        <Route path="/register" element={<RegisterPage onRegistered={refreshMe} />} />
      </Routes>

      <footer className="small" style={{ paddingBottom: 20 }}>
        Backend: {API_BASE_URL}
      </footer>
    </div>
  );
};

export default App;
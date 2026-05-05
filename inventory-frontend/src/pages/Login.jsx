import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { jwtDecode } from "jwt-decode";
import API from "../services/api";

function Login() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [isSwitching, setIsSwitching] = useState(false);

  const navigate = useNavigate();

  useEffect(() => {
    const token = localStorage.getItem("token");

    if (token) {
      try {
        const decoded = jwtDecode(token);
        const isExpired = decoded.exp * 1000 < Date.now();

        if (isExpired) {
          localStorage.clear();
        } else {
          navigate("/dashboard");
        }
      } catch {
        localStorage.clear();
      }
    }
  }, [navigate]);

  const handleLogin = async () => {
    try {
      const res = await API.post("/auth/login", {
        username,
        password,
      });

      const token = res.data;
      const decoded = jwtDecode(token);
      const role =
        decoded[
          "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        ];

      localStorage.setItem("token", token);
      localStorage.setItem("role", role);

      alert("Login successful");
      navigate("/dashboard");
    } catch (err) {
      alert(err.response?.data?.message || "Invalid credentials");
    }
  };

  const goToRegister = () => {
    setIsSwitching(true);
    setTimeout(() => navigate("/register"), 300);
  };

  return (
    <div className="auth-page">
      <div
        className={`auth-layout auth-layout-login ${
          isSwitching ? "auth-layout-switching" : ""
        }`}
      >
        <section className="auth-panel auth-panel-brand">
          <p className="eyebrow">Inventory Control</p>
          <h1>Built for fast, clear stock movement.</h1>
          <p className="auth-copy">
            Keep every item visible, every threshold in reach, and every update
            easy to act on across the day.
          </p>
        </section>

        <section className="auth-panel auth-panel-form">
          <div className="auth-card">
            <div className="auth-header">
              <h2>Sign in</h2>
              <p>Open the workspace and continue managing inventory.</p>
            </div>

            <div className="auth-form">
              <input
                className="input"
                placeholder="Username"
                value={username}
                onChange={(e) => setUsername(e.target.value)}
              />

              <input
                className="input"
                type="password"
                placeholder="Password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />

              <button className="btn btn-primary btn-block" onClick={handleLogin}>
                Login
              </button>
            </div>

            <p className="auth-switch">
              Don't have an account?
              <button className="text-link" onClick={goToRegister}>
                Register
              </button>
            </p>
          </div>
        </section>
      </div>
    </div>
  );
}

export default Login;

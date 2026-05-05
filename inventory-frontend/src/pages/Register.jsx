import { useState } from "react";
import { useNavigate } from "react-router-dom";
import API from "../services/api";

function Register() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [adminCode, setAdminCode] = useState("");
  const [isSwitching, setIsSwitching] = useState(false);

  const navigate = useNavigate();

  const handleRegister = async () => {
    try {
      await API.post("/auth/register", {
        username,
        password,
        adminCode,
      });

      alert("Registered successfully");
      navigate("/");
    } catch (err) {
      alert(err.response?.data?.message || "Registration failed");
    }
  };

  const goToLogin = () => {
    setIsSwitching(true);
    setTimeout(() => navigate("/"), 300);
  };

  return (
    <div className="auth-page">
      <div
        className={`auth-layout auth-layout-register ${
          isSwitching ? "auth-layout-switching" : ""
        }`}
      >
        <section className="auth-panel auth-panel-brand">
          <p className="eyebrow">Team Setup</p>
          <h1>Create access for smooth daily inventory work.</h1>
        </section>

        <section className="auth-panel auth-panel-form">
          <div className="auth-card">
            <div className="auth-header">
              <h2>Create account</h2>
              <p>Create a profile and start using the inventory workspace.</p>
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

              <input
                className="input"
                placeholder="Admin code (optional)"
                value={adminCode}
                onChange={(e) => setAdminCode(e.target.value)}
              />

              <button
                className="btn btn-primary btn-block"
                onClick={handleRegister}
              >
                Register
              </button>
            </div>

            <p className="auth-switch">
              Already have an account?
              <button className="text-link" onClick={goToLogin}>
                Login
              </button>
            </p>
          </div>
        </section>
      </div>
    </div>
  );
}

export default Register;

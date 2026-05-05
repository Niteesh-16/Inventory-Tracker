import React from "react";
import { useLocation, useNavigate } from "react-router-dom";

function Navbar() {
  const role = localStorage.getItem("role");
  const navigate = useNavigate();
  const location = useLocation();

  const navItems = [
    { label: "Dashboard", path: "/dashboard", adminOnly: false },
    { label: "Reports", path: "/reports", adminOnly: true },
    { label: "Alerts", path: "/alerts", adminOnly: true },
  ];

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("role");
    navigate("/");
  };

  return (
    <header className="navbar">
      <div className="navbar-brand">
        <div>
          <p className="eyebrow">Operations</p>
          <h1>Inventory Tracker</h1>
        </div>
        <span className="role-badge">{role}</span>
      </div>

      <div className="nav-links">
        {navItems
          .filter((item) => !item.adminOnly || role === "Admin")
          .map((item) => (
            <button
              key={item.path}
              className={`nav-btn ${
                location.pathname === item.path ? "nav-btn-active" : ""
              }`}
              onClick={() => navigate(item.path)}
            >
              {item.label}
            </button>
          ))}

        <button className="btn btn-secondary nav-logout" onClick={logout}>
          Logout
        </button>
      </div>
    </header>
  );
}

export default Navbar;

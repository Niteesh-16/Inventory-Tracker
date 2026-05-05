import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import API from "../services/api";
import Navbar from "../components/Navbar";

function Alerts() {
  const [items, setItems] = useState([]);
  const navigate = useNavigate();

  async function fetchLowStock() {
    try {
      const res = await API.get("/inventory/low-stock");
      setItems(res.data);
    } catch (err) {
      alert(err.response?.data?.message || "Only admin can view alerts");
    }
  }

  useEffect(() => {
    fetchLowStock();
  }, []);

  return (
    <div className="app-shell">
      <Navbar />

      <div className="container compact-page">
        <section className="page-header compact-header alerts-header">
          <div>
            <p className="eyebrow">Attention</p>
            <h2>Low stock alerts</h2>
            <p className="page-subtitle">
              Items below threshold are grouped here so restocking can happen
              quickly.
            </p>
          </div>

          <div className="embedded-metrics alerts-metrics">
            <div>
              <span className="stat-label">Needs action</span>
              <strong>{items.length}</strong>
            </div>
          </div>
        </section>

        <section className="section-card embedded-section">
          <div className="section-heading">
            <div>
              <h3>Items needing action</h3>
              <p>Restock these items before they slow down operations.</p>
            </div>
          </div>

          {items.length === 0 ? (
            <div className="empty-state empty-state-tight">
              <h4>No low stock items</h4>
              <p>Everything is currently stocked above its alert threshold.</p>
            </div>
          ) : (
            <div className="alert-list">
              {items.map((item) => (
                <article key={item.id} className="alert-card">
                  <div>
                    <h4>{item.name}</h4>
                    <p className="muted-text">Item ID #{item.id}</p>
                  </div>
                  <div className="alert-meta">
                    <span className="status-pill status-pill-alert">
                      Quantity {item.quantity}
                    </span>
                    <span className="muted-text">Below threshold</span>
                  </div>
                </article>
              ))}
            </div>
          )}

          <div className="page-actions">
            <button
              className="btn btn-primary"
              onClick={() => navigate("/dashboard")}
            >
              Back to dashboard
            </button>
          </div>
        </section>
      </div>
    </div>
  );
}

export default Alerts;

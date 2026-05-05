import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import API from "../services/api";
import Navbar from "../components/Navbar";

function Reports() {
  const [report, setReport] = useState(null);
  const [items, setItems] = useState([]);
  const [transactions, setTransactions] = useState([]);

  const navigate = useNavigate();
  const role = localStorage.getItem("role");

  async function fetchReport() {
    try {
      const res = await API.get("/inventory/report");
      setReport(res.data);
    } catch (err) {
      alert(err.response?.data?.message || "Only admin can view reports");
    }
  }

  async function fetchInventory() {
    try {
      const res = await API.get("/inventory");
      setItems(res.data);
    } catch (err) {
      alert(err.response?.data?.message || "Error fetching inventory");
    }
  }

  async function fetchTransactions() {
    try {
      const res = await API.get("/inventory/transactions");
      setTransactions(res.data);
    } catch (err) {
      alert(err.response?.data?.message || "Error fetching transactions");
    }
  }

  useEffect(() => {
    fetchReport();
    fetchInventory();
    fetchTransactions();
  }, []);

  if (role !== "Admin") {
    return <h2 className="center-text">Access denied</h2>;
  }

  if (!report) {
    return <p className="center-text">Loading...</p>;
  }

  return (
    <div className="app-shell">
      <Navbar />

      <div className="container compact-page reports-page">
        <section className="page-header compact-header reports-header">
          <div>
            <p className="eyebrow">Reporting</p>
            <h2>Inventory report</h2>
          </div>

          <div className="report-summary-strip embedded-metrics">
            <div className="report-summary-item">
              <span className="stat-label">Total items</span>
              <strong>{report.totalItems}</strong>
            </div>
            <div className="report-summary-item">
              <span className="stat-label">Total quantity</span>
              <strong>{report.totalQuantity}</strong>
            </div>
            <div className="report-summary-item">
              <span className="stat-label">Low stock count</span>
              <strong>{report.lowStockCount}</strong>
            </div>
          </div>
        </section>

        <section className="report-section embedded-section">
          <div className="section-heading">
            <div>
              <h3>Low stock items</h3>
            </div>
          </div>

          {report.lowStockItems.length === 0 ? (
            <div className="empty-state empty-state-tight">
              <h4>No low stock items</h4>
              <p>All tracked inventory is within healthy levels.</p>
            </div>
          ) : (
            <div className="report-table-shell">
              <div className="table-container report-table-container">
                <table className="table report-table">
                  <thead>
                    <tr>
                      <th>Item ID</th>
                      <th>Name</th>
                      <th>Quantity</th>
                    </tr>
                  </thead>
                  <tbody>
                    {report.lowStockItems.map((item) => (
                      <tr key={item.id} className="table-row">
                        <td>{item.id}</td>
                        <td>{item.name}</td>
                        <td>
                          <span className="status-pill status-pill-alert">
                            {item.quantity}
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}
        </section>

        <section className="report-section embedded-section">
          <div className="section-heading">
            <div>
              <h3>Total inventory</h3>
            </div>
          </div>

          <div className="report-table-shell">
            <div className="table-container report-table-container">
              <table className="table report-table">
                <thead>
                  <tr>
                    <th>Item ID</th>
                    <th>Name</th>
                    <th>Quantity</th>
                    <th>Threshold</th>
                  </tr>
                </thead>

                <tbody>
                  {items.map((item) => (
                    <tr key={item.id} className="table-row">
                      <td>{item.id}</td>
                      <td>{item.name}</td>
                      <td>{item.quantity}</td>
                      <td>{item.threshold}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </section>

        <section className="report-section embedded-section">
          <div className="section-heading">
            <div>
              <h3>Recent transactions</h3>
            </div>
          </div>

          {transactions.length === 0 ? (
            <div className="empty-state empty-state-tight">
              <h4>No transactions found</h4>
              <p>Once stock changes are made, they will appear here.</p>
            </div>
          ) : (
            <div className="report-table-shell">
              <div className="table-container report-table-container">
                <table className="table report-table">
                  <thead>
                    <tr>
                      <th>Item ID</th>
                      <th>Type</th>
                      <th>Quantity</th>
                      <th>Date</th>
                    </tr>
                  </thead>

                  <tbody>
                    {transactions.map((transaction) => (
                      <tr key={transaction.id} className="table-row">
                        <td>{transaction.inventoryId}</td>
                        <td>
                          <span className="report-type-pill">
                            {transaction.type}
                          </span>
                        </td>
                        <td>{transaction.quantity}</td>
                        <td>{new Date(transaction.createdAt).toLocaleString()}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          <div className="page-actions">
            <button
              className="btn btn-secondary"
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

export default Reports;

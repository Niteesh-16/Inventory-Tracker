import { useEffect, useState } from "react";
import API from "../services/api";
import Navbar from "../components/Navbar";

function Dashboard() {
  const [items, setItems] = useState([]);
  const [name, setName] = useState("");
  const [quantity, setQuantity] = useState("");
  const [threshold, setThreshold] = useState("");
  const [stockQty, setStockQty] = useState({});
  const [editItemId, setEditItemId] = useState(null);
  const [editName, setEditName] = useState("");
  const [editThreshold, setEditThreshold] = useState("");

  const role = localStorage.getItem("role");

  async function fetchInventory() {
    try {
      const res = await API.get("/inventory");
      setItems(res.data);
    } catch (err) {
      alert(err.response?.data?.message || "Error fetching inventory");
    }
  }

  const createItem = async () => {
    try {
      await API.post("/inventory", {
        Name: name,
        Quantity: parseInt(quantity),
        Threshold: parseInt(threshold),
      });

      setName("");
      setQuantity("");
      setThreshold("");
      fetchInventory();
    } catch (err) {
      alert(err.response?.data?.message || "Failed to create");
    }
  };

  const addStock = async (id) => {
    try {
      await API.post("/inventory/add-stock", {
        InventoryId: id,
        Quantity: parseInt(stockQty[id]),
      });

      setStockQty({ ...stockQty, [id]: "" });
      fetchInventory();
    } catch (err) {
      alert(err.response?.data?.message || "Error adding stock");
    }
  };

  const removeStock = async (id) => {
    try {
      await API.post("/inventory/remove-stock", {
        InventoryId: id,
        Quantity: parseInt(stockQty[id]),
      });

      setStockQty({ ...stockQty, [id]: "" });
      fetchInventory();
    } catch (err) {
      alert(err.response?.data?.message || "Error removing stock");
    }
  };

  const updateItem = async (id) => {
    try {
      await API.put("/inventory", {
        Id: id,
        Name: editName,
        Threshold: parseInt(editThreshold),
      });

      setEditItemId(null);
      fetchInventory();
    } catch (err) {
      alert(err.response?.data?.message || "Update failed");
    }
  };

  const totalUnits = items.reduce((sum, item) => sum + item.quantity, 0);
  const lowStockItems = items.filter((item) => item.quantity < item.threshold);

  useEffect(() => {
    fetchInventory();
  }, []);

  return (
    <div className="app-shell">
      <Navbar />

      <div className="container dashboard-container">
        <section className="page-header dashboard-header">
          <div>
            <p className="eyebrow">Overview</p>
            <h2>Inventory dashboard</h2>
            <p className="page-subtitle">
              Track stock levels, update quantities, and keep replenishment in
              view.
            </p>
          </div>

          <div className="stats-grid dashboard-stats">
            <div className="stat-tile">
              <span className="stat-label">Active items</span>
              <strong>{items.length}</strong>
            </div>
            <div className="stat-tile">
              <span className="stat-label">Units in stock</span>
              <strong>{totalUnits}</strong>
            </div>
            <div className="stat-tile">
              <span className="stat-label">Low stock</span>
              <strong>{lowStockItems.length}</strong>
            </div>
          </div>
        </section>

        {role === "Admin" && (
          <section className="section-card">
            <div className="section-heading">
              <div>
                <h3>Add inventory item</h3>
                <p>Create a new item with a starting quantity and alert level.</p>
              </div>
            </div>

            <div className="form-grid form-grid-compact">
              <input
                className="input"
                placeholder="Item name"
                value={name}
                onChange={(e) => setName(e.target.value)}
              />

              <input
                className="input"
                type="number"
                placeholder="Opening quantity"
                value={quantity}
                onChange={(e) => setQuantity(e.target.value)}
              />

              <input
                className="input"
                type="number"
                placeholder="Low stock threshold"
                value={threshold}
                onChange={(e) => setThreshold(e.target.value)}
              />

              <button className="btn btn-primary" onClick={createItem}>
                Add item
              </button>
            </div>
          </section>
        )}

        <section className="section-card">
          <div className="section-heading">
            <div>
              <h3>Current inventory</h3>
              <p>
                Compact cards keep quantity, threshold, and stock actions easy to
                scan.
              </p>
            </div>
          </div>

          <div className="inventory-grid">
            {items.map((item) => (
              <article key={item.id} className="inventory-card">
                <div className="inventory-card-top">
                  <div>
                    <h4>{item.name}</h4>
                    <p className="muted-text">Item ID #{item.id}</p>
                  </div>
                  <span
                    className={`status-pill ${
                      item.quantity <= item.threshold ? "status-pill-alert" : ""
                    }`}
                  >
                    {item.quantity <= item.threshold ? "Low stock" : "Healthy"}
                  </span>
                </div>

                {editItemId === item.id ? (
                  <div className="edit-panel">
                    <label className="field-label">Item name</label>
                    <input
                      className="input"
                      value={editName}
                      onChange={(e) => setEditName(e.target.value)}
                    />

                    <label className="field-label">Threshold</label>
                    <input
                      className="input"
                      type="number"
                      value={editThreshold}
                      onChange={(e) => setEditThreshold(e.target.value)}
                    />

                    <div className="button-row compact-actions">
                      <button
                        className="btn btn-primary"
                        onClick={() => updateItem(item.id)}
                      >
                        Save
                      </button>

                      <button
                        className="btn btn-secondary"
                        onClick={() => setEditItemId(null)}
                      >
                        Cancel
                      </button>
                    </div>
                  </div>
                ) : (
                  <div className="inventory-metrics">
                    <div>
                      <span className="metric-label">Quantity</span>
                      <strong>{item.quantity}</strong>
                    </div>
                    <div>
                      <span className="metric-label">Threshold</span>
                      <strong>{item.threshold}</strong>
                    </div>
                  </div>
                )}

                <input
                  className="input"
                  type="number"
                  placeholder="Adjust quantity"
                  value={stockQty[item.id] || ""}
                  onChange={(e) =>
                    setStockQty({ ...stockQty, [item.id]: e.target.value })
                  }
                />

                <div className="button-row compact-actions">
                  <button
                    className="btn btn-primary"
                    onClick={() => addStock(item.id)}
                  >
                    Add stock
                  </button>

                  <button
                    className="btn btn-secondary"
                    onClick={() => removeStock(item.id)}
                  >
                    Remove stock
                  </button>
                </div>

                {role === "Admin" && (
                  <div className="button-row compact-actions">
                    <button
                      className="btn btn-secondary"
                      onClick={() => {
                        setEditItemId(item.id);
                        setEditName(item.name);
                        setEditThreshold(item.threshold);
                      }}
                    >
                      Edit item
                    </button>

                    <button
                      className="btn btn-danger"
                      onClick={async () => {
                        await API.delete(`/inventory/${item.id}`);
                        fetchInventory();
                      }}
                    >
                      Delete
                    </button>
                  </div>
                )}
              </article>
            ))}
          </div>

          {items.length === 0 && (
            <div className="empty-state">
              <h4>No inventory items yet</h4>
              <p>Items you create will appear here for quick stock updates.</p>
            </div>
          )}
        </section>
      </div>
    </div>
  );
}

export default Dashboard;

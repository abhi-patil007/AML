import { useEffect, useState } from "react";

const API_BASE = "http://localhost:8080"; // Keep your actual Aml.Api HTTP port

export default function App() {
  const [transactions, setTransactions] = useState([]);
  const [alerts, setAlerts] = useState([]);
  const [accountId, setAccountId] = useState("ACC-1001");
  const [amount, setAmount] = useState("15000");
  const [currency, setCurrency] = useState("USD");
  const [country, setCountry] = useState("US");

  async function loadTransactions() {
    const res = await fetch(`${API_BASE}/api/transactions`);
    if (res.ok) setTransactions(await res.json());
  }

  async function loadAlerts() {
    const res = await fetch(`${API_BASE}/api/alerts`);
    if (res.ok) setAlerts(await res.json());
  }

  async function refreshAll() {
    await Promise.all([loadTransactions(), loadAlerts()]);
  }

  async function handleSubmit(e) {
    e.preventDefault();
    const res = await fetch(`${API_BASE}/api/transactions`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        accountId,
        amount: Number(amount),
        currency,
        counterpartyCountry: country,
      }),
    });
    if (res.ok) {
      await loadTransactions();
      // Give Kafka + Aml.Worker a moment to process and write the alert
      setTimeout(loadAlerts, 1000);
    }
  }

  useEffect(() => {
    refreshAll();
  }, []);

  return (
    <main style={{ padding: "2rem", fontFamily: "sans-serif" }}>
      <h1>AML Transaction & Alert Monitor</h1>

      <form onSubmit={handleSubmit} style={{ display: "flex", gap: "0.5rem", marginBottom: "1.5rem" }}>
        <input value={accountId} onChange={(e) => setAccountId(e.target.value)} placeholder="Account ID" required />
        <input type="number" value={amount} onChange={(e) => setAmount(e.target.value)} placeholder="Amount" required />
        <input value={currency} onChange={(e) => setCurrency(e.target.value)} placeholder="Currency" required />
        <input value={country} onChange={(e) => setCountry(e.target.value)} placeholder="Country" required />
        <button type="submit">Submit Transaction</button>
        <button type="button" onClick={refreshAll}>Refresh Alerts</button>
      </form>

      <h2>Recent Transactions</h2>
      <table border="1" cellPadding="8" style={{ marginBottom: "2rem" }}>
        <thead>
          <tr>
            <th>Account</th>
            <th>Amount</th>
            <th>Currency</th>
            <th>Country</th>
            <th>Time (UTC)</th>
          </tr>
        </thead>
        <tbody>
          {transactions.map((t) => (
            <tr key={t.id}>
              <td>{t.accountId}</td>
              <td>{t.amount}</td>
              <td>{t.currency}</td>
              <td>{t.counterpartyCountry}</td>
              <td>{t.createdAtUtc}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <h2>Triggered AML Alerts</h2>
      <table border="1" cellPadding="8">
        <thead>
          <tr>
            <th>Account</th>
            <th>Amount</th>
            <th>Reason</th>
            <th>Status</th>
            <th>Time (UTC)</th>
          </tr>
        </thead>
        <tbody>
          {alerts.map((a) => (
            <tr key={a.id}>
              <td>{a.accountId}</td>
              <td>{a.amount} {a.currency}</td>
              <td>{a.reason}</td>
              <td>{a.status}</td>
              <td>{a.createdAtUtc}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </main>
  );
}
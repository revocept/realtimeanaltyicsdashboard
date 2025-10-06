import React, { useState, useEffect } from 'react';
import { HubConnectionBuilder } from '@microsoft/signalr';
import { LineChart, Line, XAxis, YAxis, ResponsiveContainer } from 'recharts';
import './App.css';

export default function App() {
  const [data, setData] = useState([]);
  const [stats, setStats] = useState(null);
  const [alerts, setAlerts] = useState([]);

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl('http://localhost:5000/hub')
      .withAutomaticReconnect()
      .build();

    connection.start().then(() => {
      connection.on('SensorData', reading => {
        setData(prev => [...prev, reading].slice(-100));
      });
      
      connection.on('Alert', alert => {
        setAlerts(prev => [{ id: Date.now(), message: alert, time: new Date() }, ...prev].slice(0, 5));
      });
    });

    const fetchStats = () => {
      fetch('http://localhost:5000/api/sensor/stats')
        .then(r => r.json())
        .then(setStats);
    };

    fetchStats();
    const interval = setInterval(fetchStats, 5000);
    return () => clearInterval(interval);
  }, []);

  const chartData = data.map((d, i) => ({ 
    index: i, 
    value: d.value, 
    anomaly: d.isAnomaly 
  }));

  return (
    <div className="app">
      <header>
        <h1>Sensor Analytics Dashboard</h1>
        <div className="status">
          {data.length} readings | {alerts.length} alerts
        </div>
      </header>
      
      <main>
        <section className="chart">
          <h2>Live Data</h2>
          <ResponsiveContainer width="100%" height={300}>
            <LineChart data={chartData}>
              <XAxis dataKey="index" />
              <YAxis />
              <Line type="monotone" dataKey="value" stroke="#2196F3" strokeWidth={2} dot={false} />
            </LineChart>
          </ResponsiveContainer>
        </section>

        <section className="stats">
          <h2>Statistics</h2>
          {stats ? (
            <div className="stats-grid">
              <div className="stat">
                <div className="value">{stats.total.toLocaleString()}</div>
                <div className="label">Total</div>
              </div>
              <div className="stat">
                <div className="value">{stats.avg.toFixed(2)}</div>
                <div className="label">Average</div>
              </div>
              <div className="stat anomaly">
                <div className="value">{stats.anomalies}</div>
                <div className="label">Anomalies</div>
              </div>
            </div>
          ) : <div>Loading...</div>}
        </section>

        <section className="alerts">
          <h2>Recent Alerts</h2>
          {alerts.length === 0 ? (
            <div className="no-alerts">No alerts</div>
          ) : (
            alerts.map(alert => (
              <div key={alert.id} className="alert">
                <div className="message">{alert.message}</div>
                <div className="time">{alert.time.toLocaleTimeString()}</div>
              </div>
            ))
          )}
        </section>
      </main>
    </div>
  );
}
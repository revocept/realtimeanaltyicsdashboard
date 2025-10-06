# Realtime Analytics Dashboard

Real-time sensor data monitoring dashboard with anomaly detection using .NET 8 and React.

## Features
- Live sensor data visualization
- Real-time anomaly detection
- WebSocket-based updates via SignalR
- Interactive charts and statistics

## Prerequisites
- Docker & Docker Compose
- OR .NET 8 SDK + Node.js 18+

## Quick Start

### Using Docker (Recommended)
```bash
docker-compose up --build
```

### Manual Setup
```bash
# Backend
cd src/WebApi
dotnet run

# Frontend (new terminal)
cd src/WebApp
npm install
npm start
```

## Access
- **Dashboard**: http://localhost:3000
- **API**: http://localhost:5000

## Architecture
- **Backend**: .NET 8 Web API with SignalR
- **Frontend**: React with real-time charts
- **Data**: In-memory storage with simulated sensors

## Project Structure
```
src/
├── Domain/          # Core entities
├── Application/     # Business logic
├── Infrastructure/  # Data & external services
├── WebApi/         # API endpoints
└── WebApp/         # React frontend
```
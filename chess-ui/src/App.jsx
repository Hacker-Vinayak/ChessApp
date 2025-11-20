import React, { useEffect, useState } from 'react';
import ChessBoard from './components/ChessBoard.jsx';

// IMPORTANT: if your API prints a different port, change it here
const API_BASE = 'http://localhost:5193';

function App() {
  const [pieces, setPieces] = useState([]);
  const [turn, setTurn] = useState('White');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  async function loadState() {
    try {
      setLoading(true);
      setError('');
      const res = await fetch(`${API_BASE}/api/game/state`);
      if (!res.ok) {
        throw new Error(`HTTP ${res.status}`);
      }
      const data = await res.json();
      setPieces(data.pieces || []);
      setTurn(data.currentTurn || 'White');
    } catch (err) {
      console.error(err);
      setError('Failed to load game state from API');
    } finally {
      setLoading(false);
    }
  }

  // Call API once when component mounts
  useEffect(() => {
    loadState();
  }, []);

  if (loading) {
    return <div className="app">Loading game state...</div>;
  }

  if (error) {
    return (
      <div className="app">
        <p>{error}</p>
        <button onClick={loadState}>Retry</button>
      </div>
    );
  }

  return (
    <div className="app">
      <h1>Chess – React + .NET</h1>
      <p>Current turn: <strong>{turn}</strong></p>
      <button onClick={loadState}>Reload from server</button>
      <ChessBoard pieces={pieces} />
    </div>
  );
}

export default App;

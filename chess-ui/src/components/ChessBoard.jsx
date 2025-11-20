import React from 'react';

// Build a unique key from file/rank
function posKey(file, rank) {
  return `${file},${rank}`;
}

// Get symbol for a piece (just letters for now)
function getPieceSymbol(piece) {
  const map = {
    Pawn: 'P',
    Knight: 'N',
    Bishop: 'B',
    Rook: 'R',
    Queen: 'Q',
    King: 'K',
  };

  const letter = map[piece.type] || '?';
  // White = uppercase, Black = lowercase
  return piece.color === 'White' ? letter : letter.toLowerCase();
}

function ChessBoard({ pieces }) {
  // Convert list into Map: "file,rank" -> piece
  const pieceMap = new Map();
  (pieces || []).forEach(p => {
    pieceMap.set(posKey(p.file, p.rank), p);
  });

  const rows = [];

  // rank: 7 down to 0 (so rank 8 is at top)
  for (let rank = 7; rank >= 0; rank--) {
    const squares = [];

    for (let file = 0; file < 8; file++) {
      const key = posKey(file, rank);
      const piece = pieceMap.get(key);
      const isLight = (file + rank) % 2 === 0;

      squares.push(
        <div
          key={key}
          className={`square ${isLight ? 'light' : 'dark'}`}
        >
          {piece && (
            <span className="piece">
              {getPieceSymbol(piece)}
            </span>
          )}
        </div>
      );
    }

    rows.push(
      <div className="rank" key={rank}>
        {squares}
      </div>
    );
  }

  return (
    <div className="board">
      {rows}
    </div>
  );
}

export default ChessBoard;

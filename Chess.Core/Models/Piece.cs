using System.Collections.Generic;

namespace Chess.Core.Models
{
    public abstract class Piece
    {
        public PieceColor Color { get; }
        public PieceType Type { get; }

        protected Piece(PieceColor color, PieceType type)
        {
            Color = color;
            Type = type;
        }

        // Pseudo-legal moves: generated ignoring check. Later we'll filter out moves that leave king in check.
        public abstract IEnumerable<Move> GeneratePseudoLegalMoves(Board board, Position from);

        public override string ToString() => $"{Color.ToString()[0]}{Type.ToString()[0]}"; // e.g. "WP" or "BK"
    }
}

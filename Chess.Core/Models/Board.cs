using System;
using System.Text;

namespace Chess.Core.Models
{
    public class Board
    {
        // internal storage: [file,rank] (file: 0..7, rank: 0..7)
        private readonly Piece?[,] _squares = new Piece?[8, 8];

        public Piece? GetPiece(Position p) => p.IsValid() ? _squares[p.File, p.Rank] : null;

        public void SetPiece(Position p, Piece? piece)
        {
            if (!p.IsValid()) throw new ArgumentOutOfRangeException(nameof(p));
            _squares[p.File, p.Rank] = piece;
        }

        public bool IsOccupied(Position p) => GetPiece(p) != null;

        public Board Clone()
        {
            var b = new Board();
            for (int f = 0; f < 8; f++)
                for (int r = 0; r < 8; r++)
                    b._squares[f, r] = _squares[f, r];
            return b;
        }

        // Helper: pretty print board to console text (rank 8 down to 1)
        public string PrettyPrint()
        {
            var sb = new StringBuilder();
            for (int r = 7; r >= 0; r--)
            {
                sb.Append($"{r + 1} ");
                for (int f = 0; f < 8; f++)
                {
                    var p = _squares[f, r];
                    if (p == null) sb.Append(". ");
                    else sb.Append(p.ToString() + " ");
                }
                sb.AppendLine();
            }
            sb.AppendLine("  a  b  c  d  e  f  g  h");
            return sb.ToString();
        }
    }
}

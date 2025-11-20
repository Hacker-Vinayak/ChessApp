using System.Collections.Generic;
using Chess.Core.Models;

namespace Chess.Core.Pieces
{
    public class Pawn : Piece
    {
        public Pawn(PieceColor color) : base(color, PieceType.Pawn) { }

        public override IEnumerable<Move> GeneratePseudoLegalMoves(Board board, Position from)
        {
            int dir = Color == PieceColor.White ? 1 : -1;
            // one step forward
            var one = new Position(from.File, from.Rank + dir);
            if (one.IsValid() && !board.IsOccupied(one))
            {
                yield return new Move(from, one);
            }

            // two steps from starting rank
            int startRank = Color == PieceColor.White ? 1 : 6;
            var two = new Position(from.File, from.Rank + 2 * dir);
            if (from.Rank == startRank && one.IsValid() && two.IsValid() && !board.IsOccupied(one) && !board.IsOccupied(two))
            {
                yield return new Move(from, two);
            }

            // captures
            foreach (int dx in new[] { -1, 1 })
            {
                var cap = new Position(from.File + dx, from.Rank + dir);
                if (!cap.IsValid()) continue;
                var target = board.GetPiece(cap);
                if (target != null && target.Color != this.Color)
                {
                    var m = new Move(from, cap) { Type = MoveType.Capture };
                    yield return m;
                }
            }

            // NOTE: en-passant and promotions not handled here (we will add later)
        }
    }
}

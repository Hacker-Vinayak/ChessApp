using System.Collections.Generic;
using Chess.Core.Models;

namespace Chess.Core.Pieces
{
    public class Knight : Piece
    {
        private static readonly (int dx, int dy)[] Offsets =
        {
            (1, 2), (2, 1), (-1, 2), (-2, 1),
            (1, -2), (2, -1), (-1, -2), (-2, -1)
        };

        public Knight(PieceColor color) : base(color, PieceType.Knight) { }

        public override IEnumerable<Move> GeneratePseudoLegalMoves(Board board, Position from)
        {
            foreach (var (dx, dy) in Offsets)
            {
                var to = new Position(from.File + dx, from.Rank + dy);
                if (!to.IsValid()) continue;
                var target = board.GetPiece(to);
                if (target == null || target.Color != this.Color)
                {
                    var move = new Move(from, to);
                    if (target != null) move.Type = MoveType.Capture;
                    yield return move;
                }
            }
        }
    }
}

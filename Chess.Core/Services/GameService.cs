using System.Collections.Generic;
using Chess.Core.Models;
using Chess.Core.Pieces;

namespace Chess.Core.Services
{
    // This is your application-level service.
    // It owns the Board and knows whose turn it is.
    public class GameService
    {
        public Board Board { get; private set; } = new Board();
        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;

        public GameService()
        {
            SetupInitialPosition();
        }

        public void SetupInitialPosition()
        {
            Board = new Board();

            // White pawns on rank 2 (index 1)
            for (int f = 0; f < 8; f++)
            {
                Board.SetPiece(new Position(f, 1), new Pawn(PieceColor.White));
            }

            // Black pawns on rank 7 (index 6)
            for (int f = 0; f < 8; f++)
            {
                Board.SetPiece(new Position(f, 6), new Pawn(PieceColor.Black));
            }

            // White knights
            Board.SetPiece(new Position(1, 0), new Knight(PieceColor.White)); // b1
            Board.SetPiece(new Position(6, 0), new Knight(PieceColor.White)); // g1

            // Black knights
            Board.SetPiece(new Position(1, 7), new Knight(PieceColor.Black)); // b8
            Board.SetPiece(new Position(6, 7), new Knight(PieceColor.Black)); // g8

            CurrentTurn = PieceColor.White;
        }

        // Helper to expose pieces to the outside (API / UI)
        public IEnumerable<(Position pos, Piece piece)> GetAllPieces()
        {
            for (int f = 0; f < 8; f++)
            {
                for (int r = 0; r < 8; r++)
                {
                    var pos = new Position(f, r);
                    var p = Board.GetPiece(pos);
                    if (p != null)
                    {
                        yield return (pos, p);
                    }
                }
            }
        }
    }
}

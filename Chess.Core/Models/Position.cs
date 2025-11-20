using System;

namespace Chess.Core.Models
{
    public readonly struct Position
    {
        public int File { get; } // 0..7 (a..h)
        public int Rank { get; } // 0..7 (1..8)

        public Position(int file, int rank)
        {
            File = file;
            Rank = rank;
        }

        public bool IsValid() => File >= 0 && File < 8 && Rank >= 0 && Rank < 8;

        public override string ToString() => $"{(char)('a' + File)}{Rank + 1}";

        public static bool TryParse(string s, out Position pos)
        {
            // expects "e2" style
            pos = default;
            if (string.IsNullOrWhiteSpace(s) || s.Length < 2) return false;
            char f = s[0];
            if (f < 'a' || f > 'h') return false;
            if (!int.TryParse(s[1].ToString(), out int r)) return false;
            pos = new Position(f - 'a', r - 1);
            return pos.IsValid();
        }
    }
}

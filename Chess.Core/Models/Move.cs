namespace Chess.Core.Models
{
    public class Move
    {
        public Position From { get; }
        public Position To { get; }
        public MoveType Type { get; set; } = MoveType.Normal;

        public Move(Position from, Position to)
        {
            From = from;
            To = to;
        }

        public override string ToString() => $"{From}->{To}";
    }
}

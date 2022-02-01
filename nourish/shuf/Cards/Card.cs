namespace nourish.shuf.Cards
{
    internal class Card
    {
        public bool Selected { get; set; } = false;
        public Orientation Orientation { get; set; } = Orientation.FaceDown;
        public Suit Suit { get; set; } = Suit.Spades;
        public Value Value { get; set; } = Value.Ace;

        public override string ToString()
        {
            if (Orientation == Orientation.FaceDown)
                return "Unknown Card";
            return $"{Value} of {Suit}";
        }

        public void Flip()
        {
            if (Orientation == Orientation.FaceDown)
                Orientation = Orientation.FaceUp;
            else
                Orientation = Orientation.FaceDown;
        }
    }
}
using System;

namespace nourish.shuf.Cards
{
    internal static class CardExtensions
    {
        public static ConsoleColor ToColor(this Suit suit)
        {
            switch (suit)
            {
                case Suit.Clubs:
                    return ConsoleColor.Gray;
                case Suit.Spades:
                    return ConsoleColor.Gray;
                case Suit.Diamonds:
                    return ConsoleColor.Red;
                case Suit.Hearts:
                    return ConsoleColor.Red;
            }

            return ConsoleColor.White;
        }

        public static ConsoleColor ToColor(this Card card)
        {
            if (card.Orientation == Orientation.FaceDown)
                return ConsoleColor.DarkGray;
            return card.Suit.ToColor();
        }

        public static char ToChar(this Suit suit)
        {
            switch (suit)
            {
                case Suit.Clubs:
                    return '\u2663';
                case Suit.Diamonds:
                    return '\u2666';
                case Suit.Hearts:
                    return '\u2665';
                case Suit.Spades:
                    return '\u2660';
            }

            return 'X';
        }

        public static string ToPaddedString(this Value value)
        {
            var val = (int) value;
            if (val < 11 && val > 0)
                return val.ToString().PadRight(2, ' ');
            switch (val)
            {
                case 0:
                    return "A ";
                case 10:
                    return "J ";
                case 11:
                    return "Q ";
                case 12:
                    return "K ";
            }

            return "X ";
        }
    }
}
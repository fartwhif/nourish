using System;
using System.Drawing;
using System.Linq;

namespace nourish.shuf.Cards
{
    /// <summary>
    ///     https://stackoverflow.com/a/6006843
    /// </summary>
    internal class CardRender
    {
        private Point hLocation;

        public CardRender(int width, int height, Point location, ConsoleColor borderColor)
        {
            Width = width;
            Height = height;
            hLocation = location;
            BorderColor = borderColor;
        }

        public Card Card { get; set; } = null;

        public Point Location
        {
            get => hLocation;
            set => hLocation = value;
        }

        public int Width { get; set; }

        public int Height { get; set; }

        public ConsoleColor BorderColor { get; set; }

        public void RenderToConsole()
        {
            var s = "╔";
            var space = "";
            var temp = "";
            for (var i = 0; i < Width; i++)
            {
                space += " ";
                s += "═";
            }

            var spaceMinusOne = new string(space.Take(space.Length - 1).ToArray());
            var spaceMinusTwo = new string(space.Take(space.Length - 2).ToArray());

            for (var j = 0; j < Location.X; j++)
                temp += " ";

            s += "╗" + "\n";
            for (var i = 0; i < Height; i++)
            {
                string innerLine;
                if (Card != null && Card.Orientation == Orientation.FaceUp)
                {
                    if (i == 0)
                        innerLine = Card.Value.ToPaddedString() + spaceMinusTwo;
                    else if (i == 1)
                        innerLine = Card.Suit.ToChar() + spaceMinusOne;
                    else if (i == Height - 2)
                        innerLine = spaceMinusTwo + Card.Suit.ToChar() + " ";
                    else if (i == Height - 1)
                        innerLine = spaceMinusTwo + Card.Value.ToPaddedString();
                    else
                        innerLine = space;
                }
                else
                {
                    innerLine = space;
                }

                s += temp + "║" + innerLine + "║" + "\n";
            }

            s += temp + "╚";
            for (var i = 0; i < Width; i++)
                s += "═";

            s += "╝" + "\n";


            Console.ForegroundColor = Card != null ? Card.ToColor() : BorderColor;

            if (Card != null)
                if (Card.Selected)
                    Console.BackgroundColor = ConsoleColor.DarkBlue;

            Console.CursorTop = hLocation.Y;
            Console.CursorLeft = hLocation.X;
            Console.Write(s);
            Console.ResetColor();
        }
    }
}
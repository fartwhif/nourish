using System;
using System.Drawing;
using nourish.shuf.Cards;

namespace nourish.shuf.Klondike
{
    internal class KlondikeDisplay
    {
        public KlondikeDisplay(KlondikeGame Game)
        {
            game = Game;
        }

        private KlondikeGame game { get; }

        public void Paint()
        {
            Console.Clear();
            for (var i = game.Foundation.Piles.Length - 1; i > -1; i--)
                if (game.Foundation[i].Count > 0)
                    new CardRender(7, 4, GetOffsetForFoundation(i), ConsoleColor.DarkGray)
                        {Card = game.Foundation[i][^1]}.RenderToConsole();
            if (game.Waste.Count > 0)
                new CardRender(7, 4, GetOffsetForWaste(), ConsoleColor.DarkGray)
                    {Card = game.Waste[^1]}.RenderToConsole();
            if (game.Stock.Count > 0)
                new CardRender(7, 4, GetOffsetForStock(), ConsoleColor.DarkGray).RenderToConsole();
            for (var i = game.Tableau.Piles.Length - 1; i > -1; i--)
            for (var a = 0; a < game.Tableau[i].Count; a++)
                new CardRender(7, 4, GetOffsetForTableau(i, a), ConsoleColor.DarkGray) {Card = game.Tableau[i][a]}
                    .RenderToConsole();
        }

        public Point GetOffsetForStock()
        {
            return new(1, 1);
        }

        public Point GetOffsetForWaste()
        {
            return new(1 + Game.HDBP, 1);
        }

        public Point GetOffsetForFoundation(int pileId)
        {
            return new(1 + Game.HDBP * (3 + pileId), 1);
        }

        public Point GetOffsetForTableau(int tableauId, int cardId)
        {
            return new(Game.HDBP * tableauId + 1, 7 + (cardId + 1) * 1);
        }
    }
}
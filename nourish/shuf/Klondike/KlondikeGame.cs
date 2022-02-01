using System;
using nourish.shuf.Cards;

namespace nourish.shuf.Klondike
{
    internal class KlondikeGame
    {
        public KlondikeGame()
        {
            Selector = new KlondikeSelector(this);
            Display = new KlondikeDisplay(this);
        }

        public Random Prng { get; set; } = new();
        public Pile Stock { get; set; } = Pile.FullDeck();
        public Pile Waste { get; set; } = new();
        public Foundation Foundation { get; set; } = new(4);
        public Tableau Tableau { get; set; } = new(7);
        public KlondikeSelector Selector { get; set; }
        public KlondikeDisplay Display { get; set; }
        public int Score { get; set; }

        public void InitializeGame()
        {
            Stock.Shuffle(Prng);
            Move.Fan(Stock, Tableau);
            Move.Stock_to_Waste(Stock, Waste);

            //Tableau[4][^1].Selected = true;
            //Move.Tableau_to_Foundation(Tableau, 4, Foundation, 3);
            //Move.Tableau_to_Foundation(Tableau, 4, Foundation, 2);
            //Move.Tableau_to_Foundation(Tableau, 4, Foundation, 1);
            //Move.Tableau_to_Foundation(Tableau, 4, Foundation, 0);
        }


        public void Process(ConsoleKeyInfo key)
        {
            switch (key.Translate())
            {
                case KlondikeUserInput.UserInput.SelectionToggle:
                    var selection = Selector.GetSelection();
                    Score = Math.Max(0, Score + Move.Stock_to_Waste(Stock, Waste));
                    break;
            }
        }

        public void Paint()
        {
            Display.Paint();
        }
    }
}
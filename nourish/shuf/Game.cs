using System;
using nourish.shuf.Klondike;

namespace nourish.shuf
{
    internal class Game
    {
        public const int HDBP = 9;
        private Input Input { get; set; }
        private KlondikeGame Klondike { get; set; }

        public void Weave()
        {
            Input = new Input();
            Klondike = new KlondikeGame();
            Klondike.InitializeGame();
            Klondike.Paint();
            while (true)
            {
                var key = new ConsoleKeyInfo();
                if (Input.GetNextKey(out key)) Klondike.Process(key);
                Klondike.Paint();
            }
        }
    }
}
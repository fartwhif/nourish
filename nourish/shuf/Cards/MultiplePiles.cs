namespace nourish.shuf.Cards
{
    internal class MultiplePiles
    {
        public MultiplePiles(int pileCount)
        {
            Piles = new Pile[pileCount];
            for (var i = pileCount - 1; i > -1; i--) Piles[i] = new Pile();
        }

        public Pile this[int i]
        {
            get => Piles[i];
            set => Piles[i] = value;
        }

        public Pile[] Piles { get; set; }
    }
}
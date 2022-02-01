using System;
using System.Collections.Generic;

namespace nourish.shuf.Cards
{
    internal class Pile : List<Card>
    {
        public void Shuffle(Random prng)
        {
            //shuffle the deck
            for (var i = 0; i < Count; i++)
            {
                var r = prng.Next(52);
                var tmp = this[i];
                this[i] = this[r];
                this[r] = tmp;
            }
        }

        public void Remove(Suit suit)
        {
            for (var i = Count; i > -1; i++)
                if (this[i].Suit == suit)
                    RemoveAt(i);
        }

        public void Remove(Value value)
        {
            for (var i = Count; i > -1; i++)
                if (this[i].Value == value)
                    RemoveAt(i);
        }

        public static Pile FullDeck()
        {
            var d = new Pile();
            //populate the deck
            for (var i = 0; i < 4; i++)
            for (var a = 0; a < 13; a++)
                d.Add(new Card {Suit = (Suit) i, Value = (Value) a});
            return d;
        }
    }
}
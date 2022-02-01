using System.Linq;
using nourish.shuf.Cards;

namespace nourish.shuf.Klondike
{
    internal class Move
    {
        public static int Waste_to_Tableau(Pile waste, Tableau tableau, int tableauPileId)
        {
            tableau.Piles[tableauPileId].AddRange(waste.TakeLast(1));
            waste.RemoveAt(waste.Count - 1);
            return 5;
        }

        public static int Waste_to_Foundation(Pile waste, Foundation foundation, int FoundationPileId)
        {
            foundation.Piles[FoundationPileId].AddRange(waste.TakeLast(1));
            waste.RemoveAt(waste.Count - 1);
            return 10;
        }

        public static int Tableau_to_Foundation(Tableau tableau, int tableauPileId, Foundation foundation,
            int FoundationPileId)
        {
            var ret = 10;
            foundation.Piles[FoundationPileId].AddRange(tableau.Piles[tableauPileId].TakeLast(1));
            tableau[tableauPileId].RemoveAt(tableau[tableauPileId].Count - 1);
            if (tableau[tableauPileId].Count > 0) ret += Turn_over_tableau_card(tableau, tableauPileId);
            return ret;
        }

        private static int Turn_over_tableau_card(Tableau tableau, int tableauPileId)
        {
            tableau[tableauPileId][^1].Flip();
            return 5;
        }

        public static int Foundation_to_Tableau(Foundation foundation, int FoundationPileId, Tableau tableau,
            int tableauPileId)
        {
            tableau.Piles[tableauPileId].AddRange(foundation[FoundationPileId].TakeLast(1));
            foundation[FoundationPileId].RemoveAt(foundation[FoundationPileId].Count - 1);
            return -15;
        }

        private static int Recycle_waste(Pile stock, Pile waste)
        {
            waste.ForEach(k => k.Flip());
            waste.Reverse();
            stock.AddRange(waste);
            waste.Clear();
            return -100;
        }

        public static int Stock_to_Waste(Pile stock, Pile waste)
        {
            if (stock.Count < 1 && waste.Count > 0) return Recycle_waste(stock, waste);
            waste.Add(stock.Last());
            stock.RemoveAt(stock.Count - 1);
            waste[^1].Flip();
            return 0;
        }

        public static void Fan(Pile stock, Tableau tableau)
        {
            for (var i = 0; i < 7; i++)
            {
                for (var a = 0; a < i + 1; a++)
                {
                    tableau[i].AddRange(stock.TakeLast(1));
                    stock.RemoveAt(stock.Count - 1);
                }

                tableau[i][^1].Flip();
            }
        }
    }
}
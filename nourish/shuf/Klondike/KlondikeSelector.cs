using nourish.shuf.Cards;

namespace nourish.shuf.Klondike
{
    internal class Selection
    {
        public Card SelectedCard { get; set; }
        public object SelectedCollection { get; set; }
        public int SelectedColumn { get; set; }
        public int SelectedRow { get; set; }
    }

    internal class KlondikeSelector
    {
        public KlondikeSelector(KlondikeGame Game)
        {
            game = Game;
        }

        private KlondikeGame game { get; }

        public Card SelectedCard { get; set; } = null;
        //public bool SetSelection(object selectedCollection, Card selectedCard, int selectedColumn, int selectedRow)
        //{
        //    object _selectedCollection = null;
        //    Card _selectedCard = null;
        //    int _selectedColumn = -1;
        //    int _selectedRow = -1;
        //    if (GetSelection(ref _selectedCollection, ref _selectedCard, ref _selectedColumn, ref _selectedRow))
        //    {
        //        if (_selectedCard.GetHashCode() == selectedCard.GetHashCode())
        //        {
        //            return false;
        //        }
        //        else if (_selectedCollection.GetHashCode() == game.Waste.GetHashCode())
        //        {
        //            if (selectedCollection.GetHashCode() == game.Waste.GetHashCode())
        //            {
        //                return false;
        //            }
        //        }
        //    }
        //}


        public Selection GetSelection()
        {
            var sel = new Selection();
            if (game.Waste.Count > 0)
                if (game.Waste[^1].Selected)
                {
                    sel.SelectedCard = game.Waste[^1];
                    sel.SelectedCollection = game.Waste;
                    sel.SelectedColumn = 0;
                    sel.SelectedRow = game.Waste.Count - 1;
                    return sel;
                }

            for (var i = game.Foundation.Piles.Length - 1; i > -1; i--)
                if (game.Foundation[i].Count > 0)
                    if (game.Foundation[i][^1].Selected)
                    {
                        sel.SelectedCard = game.Foundation[i][^1];
                        sel.SelectedCollection = game.Foundation;
                        sel.SelectedColumn = i;
                        sel.SelectedRow = game.Foundation[i].Count - 1;
                        return sel;
                    }

            for (var i = game.Tableau.Piles.Length - 1; i > -1; i--)
            for (var a = 0; a < game.Tableau[i].Count; a++)
                if (game.Tableau[i][a].Selected)
                {
                    sel.SelectedCard = game.Tableau[i][a];
                    sel.SelectedCollection = game.Tableau[i];
                    sel.SelectedColumn = i;
                    sel.SelectedRow = a;
                    return sel;
                }

            return null;
        }
    }
}
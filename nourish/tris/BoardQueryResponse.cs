using System.Collections.Generic;

namespace nourish.tris
{
    public class BoardQueryResponse
    {
        public List<Vector2D> WasteReduced { get; set; }
        public List<Vector2D> FieldBoundary { get; set; }
        public List<Piece> NextPieces { get; set; }
        public List<Block> Waste { get; set; }
        public List<Piece.PieceType> PieceLineup { get; set; }
        public bool GameOver { get; set; }
        public Piece CurrentPiece { get; set; }
        public Piece HoldPiece { get; set; }
        public int APM { get; set; }
        public GameSave Game { get; set; }
        public string GameAsString { get; set; }
    }
}
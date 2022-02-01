using nourish.tris;

namespace nourish
{
    public class TrisTournament
    {
        public enum GameType
        {
            SinglePlayer
        }

        public GameType Type { get; set; } = GameType.SinglePlayer;
        public GameOfTris Game { get; set; }
    }
}
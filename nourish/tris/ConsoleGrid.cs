namespace nourish.tris
{
    public class TetGrid : ConsoleGrid
    {
        public TetGrid() : base(0, 0, 0, 0, false)
        {
        }

        public TetGrid(int X, int Y, int Width, int Height, bool Visible, PortType Type)
            : base(X, Y, Width, Height, Visible)
        {
            this.Type = Type;
        }

        public PortType Type { get; set; } = PortType.Field;

        //public ConsoleColor Color { get; set; }
        public string Color { get; set; }

        public Vector2D Translate(Vector2D inCoords)
        {
            if (inCoords == null) return null;

            return new Vector2D(inCoords.X + X, inCoords.Y + Y);
        }
    }

    public class Elem
    {
        public char Character { get; set; } = ' ';
        public string Color { get; set; } = "#000000";
    }

    public class ConsoleGrid : ConsoleElement
    {
        public ConsoleGrid(int X, int Y, int Width, int Height, bool Visible) : base(X, Y, Width, Height, Visible)
        {
            Data = new Elem[Width, Height];

            Clear();
        }

        public Elem[,] Data { get; set; }

        public int GetIndex(int X, int Y)
        {
            return X * Height + Y;
        }

        public void Clear()
        {
            for (var i = 0; i < Width; i++)
            for (var a = 0; a < Height; a++)
                Data[i, a] = new Elem();
        }
    }
}
namespace nourish.tris
{
    public class Block
    {
        public readonly string Color = "#000000";
        public readonly int X;
        public readonly int Y;

        public Block()
        {
        }

        public Block(int x, int y, string c)
        {
            X = x;
            Y = y;
            Color = c;
        }
        
        public Vector2D AsVector2D()
        {
            return new(X, Y);
        }
    }
}
namespace nourish.tris
{
    public class ConsoleElement : IHasWidthAndHeight, IHasLocation, IHasVisibility
    {
        public ConsoleElement(int X, int Y, int Width, int height, bool Visible)
        {
            Set(X, Y, Width, height, Visible);
        }

        public int X { get; set; }
        public int Y { get; set; }
        public bool Visible { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public void Set(int X, int Y, int Width, int height, bool Visible)
        {
            this.X = X;
            this.Y = Y;
            this.Width = Width;
            Height = height;
            this.Visible = Visible;
        }
    }

    public interface IHasVisibility
    {
        public bool Visible { get; set; }
    }

    public interface IHasLocation
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public interface IHasWidthAndHeightAndLocation : IHasWidth, IHasHeight, IHasLocation
    {
    }

    public interface IHasWidthAndHeight : IHasWidth, IHasHeight
    {
    }

    public interface IHasWidth
    {
        public int Width { get; set; }
    }

    public interface IHasHeight
    {
        public int Height { get; set; }
    }
}
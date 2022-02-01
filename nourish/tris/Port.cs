using System.Collections.Generic;

namespace nourish.tris
{
    public class Port
    {
        public Vector2D Location { get; set; }
        public List<GameOfTris.Pixel> Pixels { get; set; } = new();
        public int Width { get; set; }
        public int Height { get; set; }
        public PortType Type { get; set; }

        public Port(int locX, int locY, int width, int height, PortType type)
        {
            Location = new Vector2D(locX, locY);
            Width = width;
            Height = height;
            Type = type;
        }

        public void Clear()
        {
            Pixels.Clear();
        }
        public Vector2D Translate(Vector2D localCoords)
        {
            if (localCoords == null) return null;

            return new Vector2D(localCoords.X + Location.X, localCoords.Y + Location.Y);
        }
            
    }
}
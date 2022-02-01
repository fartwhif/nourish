namespace nourish.tris
{
    public class Color
    {
        public byte A;
        public byte B;
        public byte G;
        public byte R;

        public Color(byte A, byte R, byte G, byte B)
        {
            this.A = A;
            this.R = R;
            this.G = G;
            this.B = B;
        }

        public Color()
        {
        }

        public static Color Empty => new();

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if (obj.GetType() == typeof(Color))
                if (((Color) obj).A == A && ((Color) obj).R == R
                                         && ((Color) obj).G == G && ((Color) obj).B == B)
                    return true;
            return false;
        }

        public System.Drawing.Color ToWinColor()
        {
            return System.Drawing.Color.FromArgb(A, R, G, B);
        }

        public static Color FromWinColor(System.Drawing.Color colr)
        {
            return new(colr.A, colr.R, colr.G, colr.B);
        }
    }
}
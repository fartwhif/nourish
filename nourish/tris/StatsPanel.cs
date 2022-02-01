namespace nourish.tris
{
    public class StatsPanel : ConsoleElement
    {
        public StatsPanel(int X, int Y, bool Visible, int Width) : base(X, Y, Width, 5, Visible)
        {
            Set(X, Y, Width);
            Level = new ConsoleLabel(X, Y, Width, true, string.Empty, txt => $"Lv {txt}");
            Score = new ConsoleLabel(X, Y + 1, Width, true, string.Empty, txt => $"Sc {txt}");
            Lines = new ConsoleLabel(X, Y + 2, Width, true, string.Empty, txt => $"Li {txt}");
            Apm = new ConsoleLabel(X, Y + 3, Width, true, string.Empty, txt => $"As {txt}");
            Time = new ConsoleLabel(X, Y + 4, Width, true, string.Empty, txt => $"Ti {txt}");
        }

        public ConsoleLabel Level { get; set; }
        public ConsoleLabel Score { get; set; }
        public ConsoleLabel Lines { get; set; }
        public ConsoleLabel Apm { get; set; }
        public ConsoleLabel Time { get; set; }

        public void Write()
        {
            Level.Write();
            Score.Write();
            Lines.Write();
            Apm.Write();
            Time.Write();
        }

        public void Set(int X, int Y, int Width)
        {
            this.X = X;
            this.Y = Y;
            this.Width = Width;
        }

        public void Clear()
        {
            Level.Text = string.Empty;
            Score.Text = string.Empty;
            Lines.Text = string.Empty;
            Apm.Text = string.Empty;
            Time.Text = string.Empty;

            Write();
            Consolation.OutLine(this);
        }
    }
}
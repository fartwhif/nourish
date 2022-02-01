using System;

namespace nourish.tris
{
    public class ConsoleLabel : ConsoleElement
    {
        public ConsoleLabel(int x, int y, int width, bool visible, string text, Func<string, string> format = null) :
            base(x, y, width, 1, visible)
        {
            Set(x, y, width, visible, text);
            Format = format;
        }

        public string Text { get; set; } = string.Empty;

        private Func<string, string> Format { get; }

        private void Set(int x, int y, int width, bool visible, string text)
        {
            X = x;
            Y = y;
            Width = width;
            Height = 1;
            Text = text;
            Visible = visible;
        }

        public void Write()
        {
            if (!Visible) return;
            var txt = Format != null ? Format(Text) : Text;
            Consolation.WriteLine(X, Y, txt, ConsoleColor.White, ConsoleColor.Black, Width);
        }
    }
}
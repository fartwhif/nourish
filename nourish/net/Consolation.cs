using System;
using nourish.tris;

namespace nourish
{
    internal class Consolation
    {
        public static void Clear(TetGrid grid)
        {
            // for (var x = grid.X; x < grid.X + grid.Width; x++)
            // {
            //     for (var y = grid.Y; y < grid.Y + grid.Height; y++)
            //     {
            //         Write(x, y, ' ', grid.Color, grid.Color);
            //     }
            // }
        }

        // public static void OutLine(TetGrid _elem, ConsoleColor fg, ConsoleColor bg)
        // {
        //     ConsoleGrid elem = _elem;
        //     OutLine(_elem,fg,bg);
        // }
        // public static void OutLine(ConsoleElement elem, ConsoleColor fg, ConsoleColor bg)
        // {
        //     OutLine(elem.X, elem.Y, elem.Width, elem.Height, fg, bg);
        // }

        public static void OutLine(StatsPanel elem)
        {
            throw new NotImplementedException();
        }

        public static void OutLine(int x, int y, int width, int height, ConsoleColor fg, ConsoleColor bg)
        {
            const char tl = '╔';
            const char tb = '═';
            const char tr = '╗';
            const char lr = '║';
            const char bl = '╚';
            const char br = '╝';

            x--;
            y--;
            height++;
            width++;

            Write(x, y, tl, fg, bg);

            for (var i = x + 1; i < x + width; i++)
            {
                Write(i, y, tb, fg, bg);
                Write(i, y + height, tb, fg, bg);
            }

            Write(x + width, y, tr, fg, bg);

            for (var i = y + 1; i < y + height; i++)
            {
                Write(x, i, lr, fg, bg);
                Write(x + width, i, lr, fg, bg);
            }

            Write(x, y + height, bl, fg, bg);
            Write(x + width, y + height, br, fg, bg);
        }

        public static void WriteLine(int X, int Y, string what, ConsoleColor fg, ConsoleColor bg, int len = -1)
        {
            Console.SetCursorPosition(X, Y);
            Console.ForegroundColor = fg;
            Console.BackgroundColor = bg;
            Console.Write(what);
            if (len <= 0) return;
            var tr = len - what.Length;
            if (tr <= 0) return;
            var trs = new string(' ', tr);
            Console.Write(trs);
        }

        public static void Write(int X, int Y, char ch, ConsoleColor fg, ConsoleColor bg)
        {
            Console.SetCursorPosition(X, Y);
            Console.ForegroundColor = fg;
            Console.BackgroundColor = bg;
            Console.Write(ch);
        }
    }
}
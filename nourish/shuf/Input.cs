using System;

namespace nourish.shuf
{
    internal class Input
    {
        public Input()
        {
            Console.CursorVisible = false;
        }

        private ConsoleKeyInfo ThisKey { get; set; }
        private ConsoleKeyInfo PrevKey { get; set; }

        public bool GetNextKey(out ConsoleKeyInfo key)
        {
            PrevKey = ThisKey;
            ThisKey = Console.ReadKey();
            key = ThisKey;
            return true;
        }
    }
}
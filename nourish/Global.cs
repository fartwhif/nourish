using System;
using System.Collections.Generic;
using ElectronNET.API;

namespace nourish
{
    public class Global
    {
        private static readonly Lazy<Global> Lazy = new(() => new Global());
        public JoyConManager JoyConMgr = new();
        public List<TrisTournament> TrisGames = new();
        public static Global Instance => Lazy.Value;
        public BrowserWindow MainWin = null;
    }
}
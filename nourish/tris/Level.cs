using System;

namespace nourish.tris
{
    public class Level
    {
        private const int linesClearPerLevel = 10;
        private const int timeDifPerLevel = 39;
        private const int slowestTime = 800;
        private const int fastestTime = 33;
        public int BlockMovementTimeMilliseconds;
        public int Lev;
        public int LinesCleared;

        public Level(int level)
        {
            BlockMovementTimeMilliseconds = Math.Max(slowestTime - level * timeDifPerLevel, fastestTime);
            Lev = level;
            LinesCleared = linesClearPerLevel * (level + 1);
        }
    }
}
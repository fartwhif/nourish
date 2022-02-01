using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Timers;
using System.Xml;
using System.Xml.Serialization;

namespace nourish.tris
{
    public class Stats : ISerializable
    {
        public List<DateTime> Actions { get; set; }= new();
        public List<Level> Levels{ get; set; } = new();
        public int Apm{ get; set; }
        public Timer GameTimer{ get; set; }
        public int Level{ get; set; }
        public int Lines{ get; set; }
        public int Score{ get; set; }
        public DateTime StartTime { get; set; }= DateTime.Now;
        public int Time{ get; set; }
        public DateTime TimeRecalcAt { get; set; } = DateTime.Now;
        public int ActionCount => Actions.Count;

        public delegate void StatsChangedDelegate();

        public event StatsChangedDelegate OnStatsUpdated;

        public Stats()
        {
            GameTimer = new Timer(100) {AutoReset = false};
        }

        protected virtual void OnOnStatsUpdated()
        {
            OnStatsUpdated?.Invoke();
        }


        private void TimerTick(object sender, ElapsedEventArgs e)
        {
        }

        public void Setup(Timer gameTimer, bool newStartTime)
        {
            this.GameTimer = gameTimer;
            BuildLevels();
            if (newStartTime)
                StartTime = DateTime.Now;
        }

        public void RefreshBoard(bool paused)
        {
            RecalcTime(paused);
            RecalcApm();
            PushLabelText();
        }


        public void AddAction()
        {
            Actions.Add(DateTime.Now);
            RecalcApm();
        }

        private void RecalcApm()
        {
            Actions.RemoveAll(k => k < DateTime.Now - new TimeSpan(0, 0, 10));
            Apm = ActionCount * 6;
        }


        public void RecalcTime(bool paused)
        {
            var timeSinceLastRecalc = DateTime.Now - TimeRecalcAt;
            TimeRecalcAt = DateTime.Now;
            if (paused)
            {
                StartTime = StartTime.AddTicks(timeSinceLastRecalc.Ticks);
                Actions.ForEach(k => k.AddTicks(timeSinceLastRecalc.Ticks));
            }
            else
            {
                RecalcApm();
            }

            var runningTime = DateTime.Now - StartTime;
            Time = (int) runningTime.TotalSeconds;
        }

        public void ResetStats()
        {
            Lines = 0;
            Score = 0;
            Level = 0;
            Apm = 0;
            Time = 0;
            Actions.Clear();
            RecalcApm();
            StartTime = DateTime.Now;
            RecalcTime(false);

            GameTimer.Interval = Levels[Level].BlockMovementTimeMilliseconds;
            PushLabelText();
        }

        private void BuildLevels()
        {
            for (var i = 0; i < 21; i++)
                Levels.Add(new Level(i));
        }

        private void PushLabelText()
        {
            OnOnStatsUpdated();
        }

        public void ResetSpeed()
        {
            GameTimer.Interval = Levels[Level].BlockMovementTimeMilliseconds;
        }

        public void Recalculate(Tetris.TetrisEvent ev)
        {
            switch (ev)
            {
                case Tetris.TetrisEvent.OneRowCleared:
                    Score += 10;
                    Lines++;
                    break;
                case Tetris.TetrisEvent.TwoRowsCleared:
                    Score += 23;
                    Lines += 2;
                    break;
                case Tetris.TetrisEvent.ThreeRowsCleared:
                    Score += 36;
                    Lines += 3;
                    break;
                case Tetris.TetrisEvent.Tetris:
                    Score += 50;
                    Lines += 4;
                    break;
                case Tetris.TetrisEvent.GameOver:
                    break;
                case Tetris.TetrisEvent.PieceLanded:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(ev), ev, null);
            }

            if (Level < 20)
                if (Levels[Level].LinesCleared <= Lines)
                {
                    Level++;

                    GameTimer.Interval = Levels[Level].BlockMovementTimeMilliseconds;
                }

            PushLabelText();
        }

        #region serialization

        public Stats(SerializationInfo info, StreamingContext context)
        {
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
        }

        public override string ToString()
        {
            var serialization = new Serialize();
            return serialization.SerializeObject(this, typeof(Stats));
        }

        public static Stats FromString(string xmlString)
        {
            var s = string.Empty;
            return FromString(xmlString, ref s);
        }

        private static Stats FromString(string xmlString, ref string targetString)
        {
            var xs = new XmlSerializer(typeof(Stats));
            var memoryStream = new MemoryStream(Serialize.StringToUTF8ByteArray(xmlString));
            var xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
            return (Stats) xs.Deserialize(memoryStream);
        }

        #endregion
    }
}
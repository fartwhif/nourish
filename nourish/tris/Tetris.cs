using System;
using System.Collections.Generic;
using System.Linq;

namespace nourish.tris
{
    public class Tetris
    {
        public delegate void TetrisEventDelegate(TetrisEvent ev);

        public delegate void UpdateBlockDelegate(Vector2D block, string color, GameOfTris.GraphicsCommand add,
            PortType port);

        public enum DegreesOfFreedom
        {
            Blast,
            Spin,
            Hold,
            Down,
            Left,
            Right,
            Up
        }

        public enum TetrisEvent
        {
            GameOver,
            OneRowCleared,
            TwoRowsCleared,
            ThreeRowsCleared,
            Tetris,
            PieceLanded
        }

        public Piece CurrentPiece;
        public List<Vector2D> FieldBoundary;
        public bool GameOver;
        public Piece HoldPiece;
        public List<Piece> NextPieces = new();
        public List<Piece.PieceType> PieceLineup = new();
        private readonly Random rand = new();
        public TetrisSettings Settings = new();
        private readonly Vector2D startSpot = new(4, 0);
        public List<Block> Waste = new();

        public Tetris()
        {
            var piece = Piece.FromString(new Piece().ToString()); //precache the serialization assembly to prevent lag
        }

        public List<Vector2D> WasteReduced
        {
            get { return Waste.ConvertAll(k => k.AsVector2D()); }
        }

        private List<Vector2D> fieldBoundary
        {
            get
            {
                if (FieldBoundary != null) return FieldBoundary;
                var boundary = new List<Vector2D>();
                for (var i = 0; i < Settings.FieldWidth; i++)
                {
                    boundary.Add(new Vector2D(i, -1));
                    boundary.Add(new Vector2D(i, Settings.FieldHeight));
                }

                for (var i = 0; i < Settings.FieldHeight; i++)
                {
                    boundary.Add(new Vector2D(-1, i));
                    boundary.Add(new Vector2D(Settings.FieldWidth, i));
                }

                FieldBoundary = boundary;
                return boundary;
            }
        }

        public event UpdateBlockDelegate onUpdate;
        public event TetrisEventDelegate onTetrisEvent;

        public void Setup(TetrisSettings Settings, UpdateBlockDelegate onUpdateTarget,
            TetrisEventDelegate onTetrisEventTarget, bool NewGame)
        {
            onUpdate = onUpdateTarget;
            onTetrisEvent = onTetrisEventTarget;
            if (Settings != null)
                this.Settings = Settings;
            if (NewGame)
                advanceTheLineup();
            if (this.Settings.PreWaste > 0 && NewGame)
                InsertRandomWaste(Settings.PreWaste);
            if (!this.Settings.Hold)
                sendUpdate(null, "#000000", GameOfTris.GraphicsCommand.HideViewPort, PortType.Hold);
            else if (this.Settings.Hold)
                sendUpdate(null, "#000000", GameOfTris.GraphicsCommand.ShowViewPort, PortType.Hold);
            if (!this.Settings.Preview)
                sendUpdate(null, "#000000", GameOfTris.GraphicsCommand.HideViewPort, PortType.Preview);
            else if (this.Settings.Preview)
                sendUpdate(null, "#000000", GameOfTris.GraphicsCommand.ShowViewPort, PortType.Preview);

            var boundary = fieldBoundary; //cache the boundary
        }

        private void InsertRandomWaste(int preWaste)
        {
            var newWaste = Waste;
            var newWaste2 = new List<Block>();
            for (var newRows = 0; newRows < preWaste; newRows++)
            {
                for (var row = 0; row < Settings.FieldHeight; row++)
                {
                    var wasteRows = newWaste.FindAll(k => k.Y == row);
                    if (row == 0 && wasteRows.Count > 0)
                    {
                        sendEvent(TetrisEvent.GameOver);
                        GameOver = true;
                        return;
                    }

                    foreach (var wr in wasteRows)
                        newWaste2.Add(new Block(wr.X, wr.Y - 1, wr.Color));
                }

                var holePositions = new List<int>();
                var targetHoleCount = rand.Next(1, 9);
                var HoleCount = 0;
                do
                {
                    var thisHole = rand.Next(0, Settings.FieldWidth);
                    if (!holePositions.Contains(thisHole))
                    {
                        holePositions.Add(thisHole);
                        HoleCount++;
                    }
                } while (HoleCount < targetHoleCount);

                for (var col = 0; col < Settings.FieldWidth; col++)
                    if (!holePositions.Contains(col))
                        newWaste2.Add(new Block(col, Settings.FieldHeight - 1, Piece.GetRandomPieceColor(rand)));
                newWaste = newWaste2;
                newWaste2 = new List<Block>();
            }

            replaceWaste(newWaste);
        }

        private void replaceWaste(List<Block> newWaste)
        {
            for (var row = 0; row < Settings.FieldHeight; row++)
            for (var col = 0; col < Settings.FieldWidth; col++)
            {
                var blockExisting = Waste.Find(k => k.X == col && k.Y == row);
                var blockNew = newWaste.Find(k => k.X == col && k.Y == row);

                if (blockExisting != null && blockNew != null)
                {
                    if (blockExisting.Color == blockNew.Color)
                        continue;
                    sendUpdate(blockNew.AsVector2D(), blockNew.Color, GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Main);
                }
                else if (blockNew != null)
                {
                    sendUpdate(blockNew.AsVector2D(), blockNew.Color, GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Main);
                }
                else if (blockExisting != null)
                {
                    sendUpdate(blockExisting.AsVector2D(), "#000000", GameOfTris.GraphicsCommand.ClearBlock,
                        PortType.Main);
                }
            }

            Waste = newWaste;
        }

        private bool SwapHold()
        {
            var newCurrentPiece = new Piece();
            var newHoldPiece = new Piece();
            if (HoldPiece != null)
            {
                newCurrentPiece = Piece.FromString(HoldPiece.ToString());
            }
            else
            {
                newCurrentPiece = NextPieces[0];
                advanceTheLineup(true);
            }

            newCurrentPiece.Location = CurrentPiece.Location;
            newCurrentPiece.Blocks = Translate(Piece.GetPiece(newCurrentPiece.Type), newCurrentPiece.Location);
            newHoldPiece = Piece.FromString(CurrentPiece.ToString());
            newHoldPiece.Location = new Vector2D(0, 0);
            newHoldPiece.Blocks = Translate(Piece.GetPiece(newHoldPiece.Type), newHoldPiece.Location);


            var newBlocks = new List<Vector2D>();

            //perform wall kick if needed
            newBlocks = Translate(Piece.GetPiece(newCurrentPiece.Type), newCurrentPiece.Location);
            if (HitTest(newBlocks))
            {
                var LeftRight = newBlocks.Find(k => k.X == 0) != null;
                var newOrigin = newCurrentPiece.Location;
                while (true)
                {
                    newOrigin = MoveCursor(newOrigin, LeftRight ? DegreesOfFreedom.Right : DegreesOfFreedom.Left);
                    newBlocks = Translate(Piece.GetPiece(newCurrentPiece.Type), newOrigin);
                    if (HitTest(newBlocks, WasteReduced))
                        return false;
                    if (!HitTest(newBlocks))
                    {
                        newCurrentPiece.Location = newOrigin;
                        newCurrentPiece.Blocks =
                            Translate(Piece.GetPiece(newCurrentPiece.Type), newCurrentPiece.Location);
                        break;
                    }
                }
            }


            if (HitTest(newCurrentPiece.Blocks))
                return false;
            if (HitTest(newCurrentPiece.Blocks, WasteReduced))
                return false;


            foreach (var block in CurrentPiece.Blocks)
                sendUpdate(block, "#000000", GameOfTris.GraphicsCommand.ClearBlock, PortType.Main);
            foreach (var block in newCurrentPiece.Blocks)
                sendUpdate(block, Piece.GetPieceColor(newCurrentPiece.Type), GameOfTris.GraphicsCommand.SetBlock,
                    PortType.Main);

            if (HoldPiece == null)
            {
                foreach (var block in newHoldPiece.Blocks)
                    sendUpdate(block, Piece.GetPieceColor(newHoldPiece.Type), GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Hold);
            }
            else
            {
                foreach (var block in HoldPiece.Blocks)
                    sendUpdate(block, "#000000", GameOfTris.GraphicsCommand.ClearBlock, PortType.Hold);
                foreach (var block in newHoldPiece.Blocks)
                    sendUpdate(block, Piece.GetPieceColor(newHoldPiece.Type), GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Hold);
            }

            CurrentPiece = newCurrentPiece;
            HoldPiece = newHoldPiece;

            return true;
        }

        public bool movePiece(DegreesOfFreedom direction)
        {
            if (GameOver) return false;
            var newBlocks = new List<Vector2D>();
            var wasted = false;
            if (direction == DegreesOfFreedom.Hold)
            {
                if (!Settings.Hold) return false;
                return SwapHold();
            }

            if (direction == DegreesOfFreedom.Blast)
            {
                var newOrigin = CurrentPiece.Location;
                while (true)
                {
                    newOrigin = MoveCursor(newOrigin, DegreesOfFreedom.Down);
                    newBlocks = Translate(Piece.GetPiece(CurrentPiece.Type), newOrigin);
                    if (HitTest(newBlocks))
                    {
                        newOrigin = MoveCursor(newOrigin, DegreesOfFreedom.Up);
                        newBlocks = Translate(Piece.GetPiece(CurrentPiece.Type), newOrigin);
                        wasted = true;
                        break;
                    }

                    if (HitTest(newBlocks, WasteReduced))
                    {
                        newOrigin = MoveCursor(newOrigin, DegreesOfFreedom.Up);
                        newBlocks = Translate(Piece.GetPiece(CurrentPiece.Type), newOrigin);
                        wasted = true;
                        break;
                    }
                }

                CurrentPiece.Location = newOrigin;
            }
            else if (direction == DegreesOfFreedom.Spin)
            {
                var newPieceType = Piece.Rotate(CurrentPiece.Type);
                newBlocks = Translate(Piece.GetPiece(newPieceType), CurrentPiece.Location);
                if (HitTest(newBlocks))
                {
                    var LeftRight = newBlocks.Find(k => k.X == 0) != null;
                    var newOrigin = CurrentPiece.Location;
                    while (true)
                    {
                        newOrigin = MoveCursor(newOrigin, LeftRight ? DegreesOfFreedom.Right : DegreesOfFreedom.Left);
                        newBlocks = Translate(Piece.GetPiece(newPieceType), newOrigin);
                        if (HitTest(newBlocks, WasteReduced))
                            return false;
                        if (!HitTest(newBlocks))
                        {
                            CurrentPiece.Location = newOrigin;
                            break;
                        }
                    }
                }

                if (HitTest(newBlocks, WasteReduced))
                    return false;
                CurrentPiece.Type = newPieceType;
            }
            else
            {
                var newOrigin = MoveCursor(CurrentPiece.Location, direction);
                newBlocks = Translate(Piece.GetPiece(CurrentPiece.Type), newOrigin);
                if (HitTest(newBlocks))
                {
                    if (direction == DegreesOfFreedom.Down) wasted = true;
                    else if (direction == DegreesOfFreedom.Left || direction == DegreesOfFreedom.Right)
                        return false;
                }

                if (!wasted && HitTest(newBlocks, WasteReduced))
                {
                    if (direction == DegreesOfFreedom.Down) wasted = true;
                    else return false;
                }

                CurrentPiece.Location = newOrigin;
            }

            if (wasted)
            {
                var wastedBlocksPrimitive = direction == DegreesOfFreedom.Blast ? newBlocks : CurrentPiece.Blocks;
                var wastedBlocks = new List<Block>();
                Waste.AddRange(wastedBlocksPrimitive.ConvertAll(
                    k => new Block(k.X, k.Y, Piece.GetPieceColor(CurrentPiece.Type))));
                if (direction != DegreesOfFreedom.Blast)
                {
                    checkWaste();
                    advanceTheLineup();
                    return false;
                }
            }

            foreach (var block in newBlocks)
                if (!CurrentPiece.Blocks.Contains(block))
                    sendUpdate(block, Piece.GetPieceColor(CurrentPiece.Type), GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Main);
            foreach (var block in CurrentPiece.Blocks)
                if (!newBlocks.Contains(block))
                    sendUpdate(block, "#000000", GameOfTris.GraphicsCommand.ClearBlock, PortType.Main);
            CurrentPiece.Blocks = newBlocks;
            if (direction == DegreesOfFreedom.Blast)
            {
                checkWaste();
                advanceTheLineup();
            }

            return true;
        }

        public bool CollidesFieldBoundary(List<Vector2D> blocks)
        {
            var t = HitTest(blocks);
            foreach (var g in blocks)
                if (g.X < 0 || g.X > Constants.Columns)
                    t = true;
            foreach (var g in blocks)
                if (g.Y < 0 || g.Y > Constants.Rows)
                    t = true;
            return t;
        }

        public bool CollidesWaste(List<Vector2D> blocks)
        {
            var t = HitTest(blocks, WasteReduced);
            foreach (var g in blocks)
                if (g.X < 0 || g.X > Constants.Columns)
                    t = true;
            foreach (var g in blocks)
                if (g.Y < 0 || g.Y > Constants.Rows)
                    t = true;
            return t;
        }

        public void refreshField()
        {
            NextPieces[0].Blocks.ForEach(k => sendUpdate(k, Piece.GetPieceColor(NextPieces[0].Type),
                GameOfTris.GraphicsCommand.SetBlock, PortType.Preview));
            Waste.ForEach(k =>
                sendUpdate(k.AsVector2D(), k.Color, GameOfTris.GraphicsCommand.SetBlock, PortType.Main));
            CurrentPiece.Blocks.ForEach(k => sendUpdate(k, Piece.GetPieceColor(CurrentPiece.Type),
                GameOfTris.GraphicsCommand.SetBlock, PortType.Main));
            if (HoldPiece != null)
                HoldPiece.Blocks.ForEach(k => sendUpdate(k, Piece.GetPieceColor(HoldPiece.Type),
                    GameOfTris.GraphicsCommand.SetBlock, PortType.Hold));
        }

        public static bool HitTest(List<Vector2D> setX)
        {
            var h = setX.Where(k =>
                k.X > Constants.Columns - 1 || k.Y > Constants.Rows - 1 ||
                k.X < 0 || k.Y < 0
            ).FirstOrDefault();
            return h != null;
        }

        public static bool HitTest(List<Vector2D> setX, List<Vector2D> setY)
        {
            foreach (var block in setX)
                if (setY.Contains(block))
                    return true;
            return false;
        }

        public static List<Vector2D> Translate(List<Vector2D> piece, Vector2D origin)
        {
            return piece.ConvertAll(k => new Vector2D(k.X + origin.X, k.Y + origin.Y));
        }

        public static Vector2D MoveCursor(Vector2D origin, DegreesOfFreedom direction)
        {
            switch (direction)
            {
                case DegreesOfFreedom.Down:
                    return new Vector2D(origin.X, origin.Y + 1);
                case DegreesOfFreedom.Left:
                    return new Vector2D(origin.X - 1, origin.Y);
                case DegreesOfFreedom.Right:
                    return new Vector2D(origin.X + 1, origin.Y);
                case DegreesOfFreedom.Up:
                    return new Vector2D(origin.X, origin.Y - 1);
            }

            return new Vector2D();
        }

        private void checkWaste()
        {
            var completedRows = new List<int>();
            for (var row = 0; row < Settings.FieldHeight; row++)
            for (var column = 0; column < Settings.FieldWidth; column++)
                if (!WasteReduced.Contains(new Vector2D(column, row)))
                    break;
                else if (column + 1 == Settings.FieldWidth)
                    completedRows.Add(row);
            List<Block> newWaste = null;
            foreach (var completedRow in completedRows)
            {
                newWaste = new List<Block>();
                foreach (var wastedRow in Waste)
                    if (wastedRow.Y == completedRow) continue;
                    else if (wastedRow.Y < completedRow)
                        newWaste.Add(new Block(wastedRow.X, wastedRow.Y + 1, wastedRow.Color));
                    else if (wastedRow.Y > completedRow) newWaste.Add(wastedRow);
                foreach (var block in Waste)
                    if (!newWaste.Contains(block))
                        sendUpdate(new Vector2D(block.X, block.Y), "#000000", GameOfTris.GraphicsCommand.ClearBlock,
                            PortType.Main);
                foreach (var block in newWaste)
                    if (!Waste.Contains(block))
                        sendUpdate(new Vector2D(block.X, block.Y), block.Color, GameOfTris.GraphicsCommand.SetBlock,
                            PortType.Main);
                Waste = newWaste;
            }

            switch (completedRows.Count)
            {
                case 0:
                    sendEvent(TetrisEvent.PieceLanded);
                    break;
                case 1:
                    sendEvent(TetrisEvent.OneRowCleared);
                    break;
                case 2:
                    sendEvent(TetrisEvent.TwoRowsCleared);
                    break;
                case 3:
                    sendEvent(TetrisEvent.ThreeRowsCleared);
                    break;
                case 4:
                    sendEvent(TetrisEvent.Tetris);
                    break;
            }
        }

        private void advanceTheLineup()
        {
            advanceTheLineup(false);
        }

        private void advanceTheLineup(bool dontTouchCurrentPiece)
        {
            if (!dontTouchCurrentPiece)
            {
                if (CurrentPiece == null)
                {
                    CurrentPiece = new Piece();
                    CurrentPiece.Type = Piece.RandomStarterType(rand, ref PieceLineup);
                }
                else
                {
                    CurrentPiece = NextPieces[0];
                    NextPieces.RemoveAt(0);
                }
            }
            else
            {
                NextPieces.RemoveAt(0);
            }

            while (NextPieces.Count < 1)
            {
                var np = new Piece();
                np.Type = Piece.RandomStarterType(rand, ref PieceLineup);
                np.Location = new Vector2D(0, 0);
                np.Blocks = Translate(Piece.GetPiece(np.Type), np.Location);
                NextPieces.Add(np);
                sendUpdate(new Vector2D(0, 0), "#000000", GameOfTris.GraphicsCommand.ClearViewPort, PortType.Preview);
                foreach (var block in np.Blocks)
                    sendUpdate(block, Piece.GetPieceColor(np.Type), GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Preview);
            }

            if (!dontTouchCurrentPiece)
            {
                CurrentPiece.Location = startSpot;
                CurrentPiece.Blocks = Translate(Piece.GetPiece(CurrentPiece.Type), CurrentPiece.Location);
                foreach (var block in CurrentPiece.Blocks)
                    sendUpdate(block, Piece.GetPieceColor(CurrentPiece.Type), GameOfTris.GraphicsCommand.SetBlock,
                        PortType.Main);
                if (HitTest(CurrentPiece.Blocks, WasteReduced))
                {
                    sendEvent(TetrisEvent.GameOver);
                    GameOver = true;
                }
            }
        }

        private void sendUpdate(Vector2D block, string color, GameOfTris.GraphicsCommand cmd, PortType port)
        {
            if (onUpdate != null) onUpdate(block, color, cmd, port);
        }

        private void sendEvent(TetrisEvent ev)
        {
            if (onTetrisEvent != null)
                onTetrisEvent(ev);
        }

        public class TetrisSettings
        {
            public int FieldHeight = 0;
            public int FieldWidth = 0;
            public bool Hold = true;
            public bool Preview = true;
            public int PreWaste = 0;
        }
    }
}
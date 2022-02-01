using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace nourish.tris
{
    public class Piece
    {
        public enum PieceType
        {
            None,
            O,
            ZHoriz,
            ZVert,
            SHoriz,
            SVert,
            IHoriz,
            IVert,
            LHorizUp, //1
            LVertRight, //2
            LHorizDown, //3
            LVertLeft, //4
            JHorizUp, //1
            JVertRight, //2
            JHorizDown, //3
            JVertLeft, //4
            TUp,
            TRight,
            TDown,
            TLeft
        }

        public List<Vector2D> Blocks = new();
        public Vector2D Location = new();
        public PieceType Type = PieceType.O;

        public override string ToString()
        {
            var Serialization = new Serialize();
            return Serialization.SerializeObject(this, typeof(Piece));
        }

        public static Piece FromString(string XmlString)
        {
            var s = string.Empty;
            return FromString(XmlString, ref s);
        }

        public static Piece FromString(string XmlString, ref string TargetString)
        {
            var xs = new XmlSerializer(typeof(Piece));
            var memoryStream = new MemoryStream(Serialize.StringToUTF8ByteArray(XmlString));
            var xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
            return (Piece) xs.Deserialize(memoryStream);
        }

        public static PieceType Rotate(PieceType type)
        {
            switch (type)
            {
                case PieceType.O:
                    return PieceType.O;
                case PieceType.IHoriz:
                    return PieceType.IVert;
                case PieceType.IVert:
                    return PieceType.IHoriz;
                case PieceType.ZHoriz:
                    return PieceType.ZVert;
                case PieceType.ZVert:
                    return PieceType.ZHoriz;
                case PieceType.SHoriz:
                    return PieceType.SVert;
                case PieceType.SVert:
                    return PieceType.SHoriz;
                case PieceType.LHorizUp:
                    return PieceType.LVertRight;
                case PieceType.LVertRight:
                    return PieceType.LHorizDown;
                case PieceType.LHorizDown:
                    return PieceType.LVertLeft;
                case PieceType.LVertLeft:
                    return PieceType.LHorizUp;
                case PieceType.JHorizUp:
                    return PieceType.JVertRight;
                case PieceType.JVertRight:
                    return PieceType.JHorizDown;
                case PieceType.JHorizDown:
                    return PieceType.JVertLeft;
                case PieceType.JVertLeft:
                    return PieceType.JHorizUp;
                case PieceType.TUp:
                    return PieceType.TRight;
                case PieceType.TRight:
                    return PieceType.TDown;
                case PieceType.TDown:
                    return PieceType.TLeft;
                case PieceType.TLeft:
                    return PieceType.TUp;
            }

            return PieceType.O;
        }

        public static List<Vector2D> GetPiece(PieceType type)
        {
            var blocks = new List<Vector2D>();
            switch (type)
            {
                case PieceType.TLeft:
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(1, 2));
                    return blocks;
                case PieceType.TDown:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(2, 0));
                    blocks.Add(new Vector2D(1, 1));
                    return blocks;
                case PieceType.TRight:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(0, 2));
                    return blocks;
                case PieceType.TUp:
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(2, 1));
                    return blocks;
                case PieceType.JVertLeft:
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(0, 2));
                    blocks.Add(new Vector2D(1, 2));
                    return blocks;
                case PieceType.JHorizDown:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(2, 0));
                    blocks.Add(new Vector2D(2, 1));
                    return blocks;
                case PieceType.JVertRight:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(0, 2));
                    return blocks;
                case PieceType.JHorizUp:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(2, 1));
                    return blocks;
                case PieceType.LVertLeft:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(1, 2));
                    return blocks;
                case PieceType.LHorizDown:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(2, 0));
                    blocks.Add(new Vector2D(0, 1));
                    return blocks;
                case PieceType.LVertRight:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(0, 2));
                    blocks.Add(new Vector2D(1, 2));
                    return blocks;
                case PieceType.LHorizUp:
                    blocks.Add(new Vector2D(2, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(2, 1));
                    return blocks;
                case PieceType.O:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(1, 1));
                    return blocks;
                case PieceType.ZHoriz:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(2, 1));
                    return blocks;
                case PieceType.ZVert:
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(0, 2));
                    return blocks;
                case PieceType.SHoriz:
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(2, 0));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(0, 1));
                    return blocks;
                case PieceType.SVert:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(1, 1));
                    blocks.Add(new Vector2D(1, 2));
                    return blocks;
                case PieceType.IHoriz:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(1, 0));
                    blocks.Add(new Vector2D(2, 0));
                    blocks.Add(new Vector2D(3, 0));
                    return blocks;
                case PieceType.IVert:
                    blocks.Add(new Vector2D(0, 0));
                    blocks.Add(new Vector2D(0, 1));
                    blocks.Add(new Vector2D(0, 2));
                    blocks.Add(new Vector2D(0, 3));
                    return blocks;
            }

            return blocks;
        }

        public static PieceType RandomStarterType(Random rand, ref List<PieceType> latestPieces)
        {
            var bannedPiece = PieceType.None;
            var i = -1;
            if (latestPieces.Count > 4)
                latestPieces.RemoveAt(0);
            if (latestPieces.Count > 3)
            {
                if (latestPieces[latestPieces.Count - 1] == PieceType.ZHoriz
                    && latestPieces[latestPieces.Count - 2] == PieceType.ZHoriz
                    && latestPieces[latestPieces.Count - 3] == PieceType.ZHoriz
                    && latestPieces[latestPieces.Count - 4] == PieceType.ZHoriz)
                    bannedPiece = PieceType.ZHoriz;
                else if (latestPieces[latestPieces.Count - 1] == PieceType.SHoriz
                         && latestPieces[latestPieces.Count - 2] == PieceType.SHoriz
                         && latestPieces[latestPieces.Count - 3] == PieceType.SHoriz
                         && latestPieces[latestPieces.Count - 4] == PieceType.SHoriz)
                    bannedPiece = PieceType.SHoriz;
            }

            while (true)
            {
                i = rand.Next(7);
                switch (i)
                {
                    case 0:
                        latestPieces.Add(PieceType.O);
                        return PieceType.O;
                    case 1:
                        if (bannedPiece != PieceType.ZHoriz)
                        {
                            latestPieces.Add(PieceType.ZHoriz);
                            return PieceType.ZHoriz;
                        }

                        break;
                    case 2:
                        if (bannedPiece != PieceType.SHoriz)
                        {
                            latestPieces.Add(PieceType.SHoriz);
                            return PieceType.SHoriz;
                        }

                        break;
                    case 3:
                        latestPieces.Add(PieceType.IVert);
                        return PieceType.IVert;
                    case 4:
                        latestPieces.Add(PieceType.JHorizUp);
                        return PieceType.JHorizUp;
                    case 5:
                        latestPieces.Add(PieceType.LHorizUp);
                        return PieceType.LHorizUp;
                    case 6:
                        latestPieces.Add(PieceType.TUp);
                        return PieceType.TUp;
                }
            }
        }

        public static string GetRandomPieceColor(Random rand)
        {
            var tmp = new List<PieceType>();
            var pt = RandomStarterType(rand, ref tmp);
            return GetPieceColor(pt);
        }

        public static string GetPieceColor(PieceType type)
        {
            switch (type)
            {
                case PieceType.TLeft:
                    return
                        "#aa21ff"; //ConsoleColor.Magenta; //Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Purple));
                case PieceType.TDown:
                    return
                        "#aa21ff"; //ConsoleColor.Magenta; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Purple));
                case PieceType.TRight:
                    return
                        "#aa21ff"; //ConsoleColor.Magenta; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Purple));
                case PieceType.TUp:
                    return
                        "#aa21ff"; //ConsoleColor.Magenta; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Purple));
                case PieceType.JVertLeft:
                    return
                        "#0000ff"; //ConsoleColor.Blue; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Blue));
                case PieceType.JHorizDown:
                    return
                        "#0000ff"; //ConsoleColor.Blue; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Blue));
                case PieceType.JVertRight:
                    return
                        "#0000ff"; //ConsoleColor.Blue; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Blue));
                case PieceType.JHorizUp:
                    return
                        "#0000ff"; //ConsoleColor.Blue; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Blue));
                case PieceType.LVertLeft:
                    return
                        "#ff5500"; //ConsoleColor.DarkYellow; //  Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Orange));
                case PieceType.LHorizDown:
                    return
                        "#ff5500"; //ConsoleColor.DarkYellow; //  Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Orange));
                case PieceType.LVertRight:
                    return
                        "#ff5500"; //ConsoleColor.DarkYellow; //  Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Orange));
                case PieceType.LHorizUp:
                    return
                        "#ff5500"; //ConsoleColor.DarkYellow; //  Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Orange));
                case PieceType.O:
                    return
                        "#ffff00"; //ConsoleColor.Yellow; // Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Yellow));
                case PieceType.ZHoriz:
                    return
                        "#ff0000"; //ConsoleColor.Red;//  Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Red));
                case PieceType.ZVert:
                    return
                        "#ff0000"; //ConsoleColor.Red;//  Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Red));
                case PieceType.SHoriz:
                    return
                        "#00aa00"; //ConsoleColor.Green;// Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Lime));
                case PieceType.SVert:
                    return
                        "#00aa00"; //ConsoleColor.Green;// Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Lime));
                case PieceType.IHoriz:
                    return
                        "#55ffff"; //ConsoleColor.Cyan;// Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Cyan));
                case PieceType.IVert:
                    return
                        "#55ffff"; //ConsoleColor.Cyan;// Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Cyan));
            }

            return
                "#000000"; //ConsoleColor.Black;// Color.FromWinColor(System.Drawing.Color.FromKnownColor(KnownColor.Black));
        }
    }
}
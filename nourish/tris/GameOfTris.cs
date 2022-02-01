using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Timers;

#pragma warning disable 168

namespace nourish.tris
{
    public sealed class GameOfTris
    {
        public delegate void DrawBlockDelegate(int x, int y, string color, PortType type);

        public enum GraphicsCommand
        {
            ClearViewPort,
            HideViewPort,
            ShowViewPort,
            SetBlock,
            ClearBlock
        }

        private readonly Timer gameTimer;
        private readonly Options.OptionSettings options = new();
        private readonly Stats stats;
        private readonly Dictionary<PortType, Port> viewports = new();
        private List<Level> levels = new();


        private Tetris myTetris;

        private bool paused;

        public record Pixel
        {
            public Vector2D Location { get; set; }
            public string Color { get; set; }
        }


        public GameOfTris()
        {
            options.PreWaste = false;

            gameTimer = new Timer
            {
                Interval = 100,
                AutoReset = true
            };
            gameTimer.Elapsed += timer1_Tick;


            var origin = new Vector2D(1, 1);

            var hld = new Port(
                origin.X, origin.Y,
                Constants.ColsHold, Constants.RowsHold,
                PortType.Hold);

            var fld = new Port(
                hld.Location.X + hld.Width + 2, origin.Y,
                Constants.Columns, Constants.Rows,
                PortType.Main);

            var pre = new Port(
                fld.Location.X + fld.Width + 2, origin.Y,
                Constants.ColsPreview, Constants.RowsPreview,
                PortType.Preview);

            viewports[PortType.Hold] = hld;
            viewports[PortType.Main] = fld;
            viewports[PortType.Preview] = pre;

            stats = new Stats();
            stats.Setup(gameTimer, true);
            Reset();
            gameTimer.Start();
        }

        private static string PathBase => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        private string PathData
        {
            get
            {
                var dpath = Path.Combine(PathBase, "data");
                if (Directory.Exists(dpath)) return dpath;
                try
                {
                    Directory.CreateDirectory(dpath);
                }
                catch (Exception ex)
                {
                    // ignored
                }

                return dpath;
            }
        }

        private Tetris.TetrisSettings Settings
        {
            get
            {
                var sets = new Tetris.TetrisSettings
                {
                    FieldHeight = Constants.Rows,
                    FieldWidth = Constants.Columns,
                    PreWaste = options.PreWaste ? 5 : 0,
                    Hold = options.Hold,
                    Preview = options.Preview
                };
                return sets;
            }
        }

        private void Reset()
        {
            viewports[PortType.Main].Clear();
            viewports[PortType.Preview].Clear();
            viewports[PortType.Hold].Clear();
            myTetris = new Tetris();
            myTetris.Setup(Settings, OnUpdateBlock, OnTetrisEvent, true);
            stats.ResetStats();
            paused = false;
        }

        private void timer1_Tick(object sender, ElapsedEventArgs e)
        {
            stats.RecalcTime(paused);
            if (!paused) myTetris.movePiece(Tetris.DegreesOfFreedom.Down);
        }

        private void OnTetrisEvent(Tetris.TetrisEvent ev)
        {
            if (ev == Tetris.TetrisEvent.GameOver)
            {
                gameTimer.Stop();
                myTetris.onUpdate -= OnUpdateBlock;
            }
            else
            {
                stats.Recalculate(ev);
            }
        }

        public event DrawBlockDelegate OnDrawBlock;

        private void OnOnDrawBlock(int x, int y, string color, PortType type)
        {
            OnDrawBlock?.Invoke(x, y, color, type);
        }


        private void OnUpdateBlock(Vector2D block, string color, GraphicsCommand updateType, PortType portType)
        {
            var port = viewports[portType];
            var localCoords = block;
            var globalCoords = port.Translate(localCoords);
            try
            {
                switch (updateType)
                {
                    case GraphicsCommand.ShowViewPort:
                        // todo: send graphics
                        break;
                    case GraphicsCommand.HideViewPort:
                        // todo: send graphics
                        break;
                    case GraphicsCommand.ClearBlock:
                        port.Pixels.RemoveAll(k => k.Location.X == block.X && k.Location.Y == block.Y);
                        port.Pixels.Add(new Pixel() {Color = color, Location = localCoords});
                        OnOnDrawBlock(localCoords.X, localCoords.Y, "#000000", portType);
                        break;
                    case GraphicsCommand.ClearViewPort:
                        port.Clear();
                        // todo: send graphics
                        break;
                    case GraphicsCommand.SetBlock:
                        port.Pixels.RemoveAll(k => k.Location.X == block.X && k.Location.Y == block.Y);
                        port.Pixels.Add(new Pixel() {Color = color, Location = localCoords});
                        OnOnDrawBlock(localCoords.X, localCoords.Y, color, portType);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(updateType), updateType, null);
                }
            }
            catch (Exception ex)
            {
                //something bad happened
                Debug.WriteLine(ex.ToString());
                Debugger.Break();
            }
        }


        public void GameLoop()
        {
            Console.CursorVisible = false;

            while (true)
            {
                var key = Console.ReadKey(true);
                OnKeyDown(key.Key);
            }
        }

        private void test()
        {
        }

        public void Move(Tetris.DegreesOfFreedom dof)
        {
            if (myTetris.movePiece(dof))
                stats.AddAction();
        }

        private void OnKeyDown(ConsoleKey e)
        {
            if (paused && e != ConsoleKey.G && e != ConsoleKey.B) return;
            // ReSharper disable once SwitchStatementMissingSomeEnumCasesNoDefault
            switch (e)
            {
                case ConsoleKey.Tab:
                {
                    test();
                    break;
                }
                case ConsoleKey.S:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Down))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.A:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Left))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.D:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Right))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.W:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Spin))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.C:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Blast))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.F:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Hold))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.Spacebar:
                {
                    if (myTetris.movePiece(Tetris.DegreesOfFreedom.Blast))
                        stats.AddAction();
                    break;
                }
                case ConsoleKey.G:
                    TogglePause();
                    break;
            }
        }

        public void TogglePause()
        {
            paused = !paused;
            gameTimer.Enabled = !paused;
        }

        // private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        // {
        //     reset();
        // }
        // private void AdjustGUI()
        // {
        //     this.AdjustGUI(null, null);
        // }
        // private void AdjustGUI(object sender, EventArgs e)
        // {
        //     if (blockMultiResize) return;
        //     int maxWidth = this.Width - 0;
        //     int maxHeight = this.Height - 75;
        //     int properWidth = 0;
        //     int properHeight = 0;
        //     if ((int)(maxWidth * 2) > maxHeight)
        //     {
        //         properWidth = (int)(maxHeight / 2);
        //         properHeight = maxHeight;
        //     }
        //     else
        //     {
        //         properWidth = maxWidth;
        //         properHeight = (int)(maxWidth * 2);
        //     }
        //     bool holdVisible = true;
        //     bool previewVisible = true;
        //     if (Viewports.Count > 0)
        //     {
        //         if (!Viewports[ViewPort.PortType.Hold].IsVisible)
        //             holdVisible = false;
        //         if (!Viewports[ViewPort.PortType.Preview].IsVisible)
        //             previewVisible = false;
        //     }
        //     if (holdVisible)
        //     {
        //         gbHold.Width = (int)(properWidth * 0.4);
        //         gbHold.Height = (int)(properWidth * 0.4);
        //         gbHold.Left = 5;
        //         tlpField.Left = gbHold.Left + gbHold.Width + 5;
        //     }
        //     else
        //     {
        //         tlpField.Left = 5;
        //     }
        //     tlpField.Width = (int)(properWidth * 1);
        //     tlpField.Height = properHeight;
        //     int statsTop = gbPreview.Top;
        //     if (previewVisible)
        //     {
        //         gbPreview.Width = (int)(properWidth * 0.4);
        //         gbPreview.Height = (int)(properWidth * 0.4);
        //         gbPreview.Left = tlpField.Left + tlpField.Width + 5;
        //         statsTop = gbPreview.Top + gbPreview.Height;
        //     }
        //     //lblNext.Left = tlpPreview.Left;
        //     gbStats.Left = tlpField.Left + tlpField.Width + 5;
        //     gbStats.Top = statsTop;
        //     btnPause.Top = gbStats.Top + 86;
        //     btnPause.Left = gbStats.Left;
        //     BtnNew.Top = btnPause.Top + 22;
        //     BtnNew.Left = gbStats.Left;
        //     btnNextTrack.Top = BtnNew.Top + 22;
        //     btnNextTrack.Left = BtnNew.Left;
        //     cbbAi.Top = btnNextTrack.Top + 22;
        //     cbbAi.Left = btnNextTrack.Left;
        //     lblGameOver.Top = cbbAi.Top + 22;
        //     lblGameOver.Left = cbbAi.Left;
        //
        //     int fieldWidth = tlpField.Width + 5;
        //     int holdWidth = gbHold.Width + 5;
        //     if (!holdVisible) holdWidth = 0;
        //     int previewWidth = 0;
        //     if (previewVisible) previewWidth = gbPreview.Width + 5;
        //     int statsWidth = gbStats.Width + 5;
        //     int thirdColumnWidth = Math.Max(previewWidth, statsWidth);
        //     int actualMinWidth = holdWidth + fieldWidth + thirdColumnWidth + 20;
        //     if (this.Width < actualMinWidth)
        //     {
        //         blockMultiResize = true;
        //         if (IsHandleCreated)
        //             this.Invoke(new resizeFormDelegate(resizeForm), actualMinWidth);
        //         blockMultiResize = false;
        //     }
        //     blockMultiResize = true;
        //     if (IsHandleCreated)
        //         this.Invoke(new resizeViewportsDelegate(resizeViewports));
        //     blockMultiResize = false;
        // }
        // private delegate void resizeViewportsDelegate();
        // private void resizeViewports()
        // {
        //     Viewports[ViewPort.PortType.Field].resizePanels();
        //     Viewports[ViewPort.PortType.Hold].resizePanels();
        //     Viewports[ViewPort.PortType.Preview].resizePanels();
        // }
        // private delegate void resizeFormDelegate(int width);
        // private void resizeForm(int width)
        // {
        //     this.Width = width;
        // }
        // private bool blockMultiResize = false;
        // private void Form1_Shown(object sender, EventArgs e)
        // {
        //     this.AdjustGUI();
        // }
        // private void BtnNew_Click(object sender, EventArgs e)
        // {
        //     currentGameSaveFilePath = "";
        //     Text = "Tetris";
        //     if (paused)
        //         togglePause();
        //     reset();
        //     tlpField.Focus();
        //
        //     if (zeta != null)
        //     {
        //         zeta.onMove -= zeta_onMove;
        //         zeta.onBoardQuery -= zeta_onBoardQuery;
        //         zeta.Dispose();
        //         initZeta();
        //     }
        // }
        // private void tlpField_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        // {
        //     OnKeyDown(new KeyEventArgs(e.KeyData));
        // }
        // private void btnPause_Click(object sender, EventArgs e)
        // {
        //     if (!myTetris.GameOver)
        //         togglePause();
        //     tlpField.Focus();
        // }
        // private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        // {
        //     if (!paused) togglePause();
        //     About about = new About();
        //     about.ShowDialog(this);
        // }
        // private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        // {
        //     Application.Exit();
        // }

        // private void log(Exception ex)
        // {
        //     MessageBox.Show(string.Format("Exception: {0} {1}", ex.Message, ex.StackTrace.Split('\n')[0]));
        // }

        // private string currentGameSaveFilePath = "";
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!paused) TogglePause();
            var saveContent = GetSaveContent();
            // var sfd = new SaveFileDialog();
            // sfd.Filter = "Tetris Game Save File|*.tgs";
            // if (sfd.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            // {
            //     saveGame(sfd.FileName, saveContent);
            // }
        }

        // private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        // {
        //     if (string.IsNullOrWhiteSpace(currentGameSaveFilePath)) { if (!paused) togglePause(); saveAsToolStripMenuItem_Click(null, null); return; }
        //     if (!File.Exists(currentGameSaveFilePath)) { saveAsToolStripMenuItem_Click(null, null); return; }
        //     var saveContent = getSaveContent();
        //     saveGame(currentGameSaveFilePath, saveContent);
        // }
        private string GetSaveContent()
        {
            var saveContent = new GameSave(stats, myTetris).ToString();
            var saveContent2 = new GameSave(stats, myTetris)
            {
                Signature = Convert.ToBase64String(Encryption2.Encrypt(Encryption.Md5AsBytes(saveContent))),
                Version = Constants.Version
            };
            return saveContent2.ToString();
        }

        // private bool VerifySignature(string proposedSignature, string content)
        // {
        //     if (string.IsNullOrWhiteSpace(proposedSignature)) return false;
        //     var decryptedSigNormal = new byte[16];
        //     var decryptedSig = Encryption2.Decrypt(Convert.FromBase64String(proposedSignature));
        //     if (decryptedSig == null) return false;
        //     Buffer.BlockCopy(decryptedSig, 0, decryptedSigNormal, 0, 16);
        //     var expectedSig = Encryption.Md5AsBytes(content);
        //     var a = Convert.ToBase64String(decryptedSigNormal);
        //     var b = Convert.ToBase64String(expectedSig);
        //     return (a == b);
        // }
        // private void saveGame(string file, string content)
        // {
        //     if (File.Exists(file))
        //         File.Delete(file);
        //     var fstream = File.Open(file, FileMode.CreateNew);
        //     var bytes = Serialize.StringToUTF8ByteArray(content);
        //     fstream.Write(bytes, 0, bytes.Length);
        //     fstream.Close();
        //     currentGameSaveFilePath = file;
        //     this.Text = string.Format("Tetris - {0}", file);
        // }
        // private void openToolStripMenuItem_Click(object sender, EventArgs e)
        // {
        //     if (!paused) togglePause();
        //     var ofd = new OpenFileDialog();
        //     ofd.Filter = "Tetris Game Save File|*.tgs";
        //     if (ofd.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
        //     {
        //         if (File.Exists(ofd.FileName))
        //         {
        //             if (restoreGame(ofd.FileName))
        //             {
        //                 currentGameSaveFilePath = ofd.FileName;
        //                 this.Text = string.Format("Tetris - {0}", ofd.FileName);
        //             }
        //         }
        //     }
        // }
        // private bool restoreGame(string file)
        // {
        //     if (!File.Exists(file)) return false;
        //     var fstream = File.Open(file, FileMode.Open);
        //     var bytes = new byte[fstream.Length];
        //     fstream.Read(bytes, 0, bytes.Length);
        //     fstream.Close();
        //     var xml = Serialize.UTF8ByteArrayToString(bytes);
        //     var save = GameSave.FromString(xml);
        //     //save.Version = Constants.Version;//prevent version changes from ruining forward compatibility, additions/changes/removals of fields will break compatibility regardless
        //     if (!VerifySignature(save.Signature, new GameSave(save.Stats, save.Tetris).ToString()))
        //     {
        //         MessageBox.Show("Invalid or unsupported game save file.");
        //         return false;
        //     }
        //     this.stats = save.Stats;
        //     stats.recalcTime(true);
        //     this.stats.Setup(gameTimer, lblLvl, lblScore, lblLines, lblAPM, lblTime, false);
        //     this.stats.resetSpeed();
        //     this.myTetris = save.Tetris;
        //     lblGameOver.Visible = false;
        //     myTetris.Setup(null, onUpdateBlock, onTetrisEvent, false);
        //     Viewports[ViewPort.PortType.Field].clear();
        //     Viewports[ViewPort.PortType.Preview].clear();
        //     Viewports[ViewPort.PortType.Hold].clear();
        //     myTetris.refreshField();
        //     stats.refreshBoard(paused);
        //     if (myTetris.GameOver)
        //     {
        //         gameTimer.Enabled = false;
        //         myTetris.onUpdate -= onUpdateBlock;
        //         lblGameOver.Visible = true;
        //     }
        //     else
        //     {
        //         gameTimer.Enabled = true;
        //     }
        //     return true;
        // }
        // private void newToolStripMenuItem_Click(object sender, EventArgs e)
        // {
        //     BtnNew_Click(null, null);
        // }
        // private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        // {
        //     if (!paused) togglePause();
        //     Options o = new Options();
        //     o.Owner = this;
        //     options = o.ShowOptions(options);
        //     if (!options.Music)
        //     {
        //         mp.ContinuePlaying = false;
        //         btnNextTrack.Enabled = false;
        //     }
        //     else if (options.Music && mp.ContinuePlaying == false)
        //     {
        //         mp.PlayAll();
        //         btnNextTrack.Enabled = true;
        //     }
        // }
        // private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        // {
        //     mp.ContinuePlaying = false;
        //     try
        //     {
        //         Thread.Sleep(110);
        //         zeta.Dispose();
        //     }
        //     catch { }
        // }
        // private void btnNextTrack_Click(object sender, EventArgs e)
        // {
        //     mp.ForceNextTrack = true;
        //     tlpField.Focus();
        // }
        // private AITypes currentAI = AITypes.AI_None;
        // private void manageCurrentAI()
        // {
        //     switch (currentAI)
        //     {
        //         case AITypes.AI_None:
        //             return;
        //         case AITypes.AI_Zeta:
        //             if (zeta != null) return;
        //             initZeta();
        //             break;
        //         case AITypes.AI_Zeee:
        //             if (zeta != null) return;
        //             initZeta();
        //             break;
        //     }
        // }
        // private void initZeta()
        // {
        //     zeta = new Zeta();
        //     zeta.onMove += zeta_onMove;
        //     zeta.onBoardQuery += zeta_onBoardQuery;
        //     zeta.TreeMode = true;
        // }
        // private BoardQueryResponse zeta_onBoardQuery()
        // {
        //     var bqr = new BoardQueryResponse();
        //     bqr.FieldBoundary = myTetris.FieldBoundary;
        //     bqr.WasteReduced = myTetris.WasteReduced;
        //     bqr.NextPieces = myTetris.NextPieces;
        //     bqr.Waste = myTetris.Waste;
        //     bqr.PieceLineup = myTetris.PieceLineup;
        //     bqr.GameOver = myTetris.GameOver;
        //     bqr.CurrentPiece = myTetris.CurrentPiece;
        //     bqr.HoldPiece = myTetris.HoldPiece;
        //     bqr.APM = stats.ActionCount * 6;
        //     bqr.GameAsString = new GameSave(this.stats, this.myTetris).ToString();
        //     bqr.Game = GameSave.FromString(bqr.GameAsString);
        //     return bqr;
        // }
        // public delegate void zeta_onMoveDelegate(Tetris.DegreesOfFreedom move);
        // private void zeta_onMove(Tetris.DegreesOfFreedom move)
        // {
        //     if (currentAI != AITypes.AI_Zeta && currentAI != AITypes.AI_Zeee) return;
        //     if (paused) return;
        //     if (myTetris.GameOver && currentAI == AITypes.AI_Zeta) return;
        //
        //     if (InvokeRequired)
        //     {
        //         this.Invoke(new zeta_onMoveDelegate(zeta_onMove), new object[] { move });
        //         return;
        //     }
        //     if (myTetris.GameOver && currentAI == AITypes.AI_Zeee)
        //     {
        //         reset();
        //     }
        //     if (myTetris.movePiece(move))
        //         stats.AddAction();
        //
        //
        // }
        // private Zeta zeta = null;
        // private enum AITypes
        // {
        //     AI_None,
        //     AI_Zeta,
        //     AI_Zeee
        // }
        // private void cbbAi_SelectedIndexChanged(object sender, EventArgs e)
        // {
        //     switch (cbbAi.SelectedIndex)
        //     {
        //         case 0:
        //             currentAI = AITypes.AI_None;
        //             manageCurrentAI();
        //             break;
        //         case 1:
        //             currentAI = AITypes.AI_Zeta;
        //             manageCurrentAI();
        //             break;
        //         case 2:
        //             currentAI = AITypes.AI_Zeee;
        //             manageCurrentAI();
        //             break;
        //     }
        //     tlpField.Focus();
        // }
    }
}
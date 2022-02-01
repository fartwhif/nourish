// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading;
// using System.Threading.Tasks;
//
// namespace nourish.tris
// {
//     public class CrapRuntime : IDisposable
//     {
//         public const int MAX_MOVES = 100;
//         public void Dispose()
//         {
//             if (TrainOfThought != null)
//                 try { TrainOfThought.Abort(); }
//                 catch { }
//         }
//         private Thread TrainOfThought = null;
//         private Tetris.DegreesOfFreedom NextRandomMove
//         {
//             get
//             {
//                 while (true)
//                 {
//                     var values = Enum.GetValues(typeof(Tetris.DegreesOfFreedom));
//                     Tetris.DegreesOfFreedom g = (Tetris.DegreesOfFreedom)values.GetValue(random.Next(values.Length));
//                     if (
//                         g == Tetris.DegreesOfFreedom.Hold ||
//                         //g == Tetris.DegreesOfFreedom.Down ||
//                         g == Tetris.DegreesOfFreedom.Left ||
//                         g == Tetris.DegreesOfFreedom.Right ||
//                         g == Tetris.DegreesOfFreedom.Spin)
//                         return g;
//                 }
//             }
//         }
//         private Random random = null;
//         public Tetris myGame = null;
//         public void Run()
//         {
//             TrainOfThought = new Thread(new ThreadStart(Run2));
//             TrainOfThought.Start();
//         }
//
//         public void Run2()
//         {
//
//             //int cursor = 0;
//             //while (!myGame.GameOver && !Finished)
//             //{
//
//             //    switch (cursor)
//             //    {
//             //        case 0:
//             //            //if (!myGame.GameOver){
//             //            //while(!myGame.GameOver)
//             //            //Move(Constants.MvDown)
//             //            //}
//             //            break;
//             //        case 1:
//             //            break;
//             //        case 2:
//             //            break;
//             //        case 3:
//             //            break;
//             //        case 4:
//             //            break;
//             //        case 5:
//             //            break;
//             //        case 6:
//             //            break;
//             //        case 7:
//             //            break;
//             //        case 8:
//             //            break;
//             //        case 9:
//             //            break;
//             //        case 10:
//             //            break;
//             //    }
//             //}
//
//
//             while (!Finished)
//             {
//                 Move(NextRandomMove);
//             }
//         }
//         private string Source = null;
//         public CrapRuntime(GameSave game, string source)
//         {
//             Source = source;
//             SetupModeA(game);
//             random = new Random();
//         }
//         private void SetupModeB()
//         {
//             myGame = new Tetris();
//             _MoveHistory = new List<Tetris.DegreesOfFreedom>();
//             myGame.Setup(null, onUpdateBlock, onTetrisEvent, false);
//         }
//         private void SetupModeA(GameSave game)
//         {
//             myGame = game.Tetris;
//             _MoveHistory = new List<Tetris.DegreesOfFreedom>();
//             myGame.onTetrisEvent += myGame_onTetrisEvent;
//             myGame.onUpdate += myGame_onUpdate;
//         }
//         void myGame_onUpdate(Vector2D block, Color color, MainForm.GraphicsCommand add, PortType port)
//         {
//         }
//         private void onUpdateBlock(Vector2D block, Color color, MainForm.GraphicsCommand updateType, PortType port)
//         {
//         }
//         void myGame_onTetrisEvent(Tetris.TetrisEvent ev)
//         {
//             processEvent(ev);
//         }
//         private void onTetrisEvent(Tetris.TetrisEvent ev)
//         {
//             processEvent(ev);
//         }
//         private void processEvent(Tetris.TetrisEvent ev)
//         {
//             if (Finished) return;
//             switch (ev)
//             {
//                 case Tetris.TetrisEvent.GameOver:
//                     TotalScore = 0;
//                     sendFinishedEvent(0);
//                     break;
//                 case Tetris.TetrisEvent.OneRowCleared:
//                     TotalScore = 1;
//                     sendFinishedEvent(1);
//                     break;
//                 case Tetris.TetrisEvent.TwoRowsCleared:
//                     TotalScore = 2;
//                     sendFinishedEvent(2);
//                     break;
//                 case Tetris.TetrisEvent.ThreeRowsCleared:
//                     TotalScore = 3;
//                     sendFinishedEvent(3);
//                     break;
//                 case Tetris.TetrisEvent.Tetris:
//                     TotalScore = 4;
//                     sendFinishedEvent(4);
//                     break;
//                 case Tetris.TetrisEvent.PieceLanded:
//                     TotalScore = 0;
//                     sendFinishedEvent(0);
//                     break;
//             }
//             XS = GetPackScore(myGame.CurrentPiece);//actually, the current piece would have been replaced in the Tetris class by now
//             Finished = true;
//         }
//         public void Move(Tetris.DegreesOfFreedom move)
//         {
//             _MoveHistory.Add(move);
//             myGame.movePiece(move);
//             XS = GetPackScore(myGame.CurrentPiece);
//
//             if (_MoveHistory.Count > MAX_MOVES) { Defaulted = true; Finished = true; }
//         }
//         public DateTime WhenStarted = DateTime.Now;
//         public int XS = 0;
//         private static int GetPackScore(Piece p)
//         {
//             return GetPackScore2(p.Blocks);
//         }
//         private static int GetPackScore2(List<Vector2D> blocks)
//         {
//             return blocks.Sum(k => k.Y);
//         }
//         public List<Tetris.DegreesOfFreedom> MoveHistory { get { return _MoveHistory; } }
//         private List<Tetris.DegreesOfFreedom> _MoveHistory = null;
//         public int TotalScore = 0;
//         public bool Finished = false;
//         public bool Defaulted = false;
//         public delegate void FinishedDelegate(CrapRuntime r, int TotalScore);
//         public event FinishedDelegate onFinished;
//         private void sendFinishedEvent(int score)
//         {
//             if (onFinished != null)
//                 onFinished(this, score);
//         }
//     }
// }


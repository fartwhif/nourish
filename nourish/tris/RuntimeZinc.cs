// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading;
// using System.Threading.Tasks;
//
// namespace nourish.tris
// {
//     public class Runtime : IDisposable
//     {
//         public const int MAX_MOVES = 100;
//         public void Dispose()
//         {
//             if (TrainOfThought != null)
//                 try { TrainOfThought.Abort(); }
//                 catch { }
//         }
//         private Thread TrainOfThought = null;
//         private Random random = null;
//         public Tetris myGame = null;
//         public void Run()
//         {
//             TrainOfThought = new Thread(new ThreadStart(ActuallyRun));
//             TrainOfThought.Start();
//         }
//         private string Source = null;
//         public Runtime(GameSave game, string source)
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
//         void myGame_onUpdate(Vector2D block, Color color, MainForm.GraphicsCommand add, ViewPort.PortType port)
//         {
//         }
//         private void onUpdateBlock(Vector2D block, Color color, MainForm.GraphicsCommand updateType, ViewPort.PortType port)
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
//                 case Tetris.TetrisEvent.PieceLanded:
//                     TotalScore = 1;
//                     sendFinishedEvent(0);
//                     break;
//                 case Tetris.TetrisEvent.OneRowCleared:
//                     TotalScore = 2;
//                     sendFinishedEvent(1);
//                     break;
//                 case Tetris.TetrisEvent.TwoRowsCleared:
//                     TotalScore = 3;
//                     sendFinishedEvent(2);
//                     break;
//                 case Tetris.TetrisEvent.ThreeRowsCleared:
//                     TotalScore = 4;
//                     sendFinishedEvent(3);
//                     break;
//                 case Tetris.TetrisEvent.Tetris:
//                     TotalScore = 5;
//                     sendFinishedEvent(4);
//                     break;
//
//
//             }
//             PackScore = GetPackScore(myGame.CurrentPiece);
//             //if (TotalScore < 1)
//             //{
//
//             //}
//             //XS = GetPackScore(myGame.CurrentPiece);//actually, the current piece would have been replaced in the Tetris class by now
//             Finished = true;
//         }
//         public int PackScore = 0;
//         public void Move(Tetris.DegreesOfFreedom[] move)
//         {
//             if (Finished) return;
//             _MoveHistory.AddRange(move);
//             foreach (var mv in move)
//             {
//                 var pieceMoved = myGame.movePiece(mv);
//                 if (!pieceMoved)
//                 {
//
//                 }
//             }
//             //move.ToList().ForEach(k => myGame.movePiece(k));
//             XS = GetPackScore(myGame.CurrentPiece);
//
//             if (_MoveHistory.Count > MAX_MOVES) { Defaulted = true; Finished = true; }
//         }
//         public int index_g = 0;
//         private GameSave _gameSave = null;
//         public GameSave GS
//         {
//             get
//             {
//                 if (_gameSave == null)
//                 {
//                     _gameSave = GameSave.FromString(this.Source);
//                 }
//                 return null;
//             }
//         }
//         List<Runtime> runtimes = new List<Runtime>();
//
//         public Constants.BestGuess guess = null;
//         public bool root = true;
//         public void ActuallyRun()
//         {
//             if (root)
//             {
//                 var moves = Constants.AllPieceOrientations(myGame.CurrentPiece);
//                 moves = Constants.Scatter(moves);
//                 foreach (var crudePossibility in moves)
//                 {
//                     foreach (var dof in crudePossibility.MoveSequence.ToArray())
//                     {
//                         Thread.Sleep(500);
//                         Move(new Tetris.DegreesOfFreedom[] { dof });
//                     }
//
//
//
//                     //if (!myGame.CollidesFieldBoundary(crudePossibility.Piece.Blocks))
//                     //{
//                     //    //Runtime r = new Runtime(_gameSave, this.Source);
//                     //    Runtime r = new Runtime(GameSave.FromString(this.Source), this.Source);
//                     //    r.myGame.CurrentPiece = crudePossibility.Piece;
//                     //    r.root = false;
//                     //    r.guess = crudePossibility;
//                     //    r.onFinished += r_onFinished;
//                     //    runtimes.Add(r);
//                     //}
//                     //else
//                     //{
//                     //    //wtf
//                     //}
//                 }
//                 for (int i = 0; i < runtimes.Count; i++)
//                 {
//                     var runt = runtimes[i];
//                     runt.Run();
//                 }
//             }
//
//
//
//             if (!root)
//             {
//                 Move(guess.MoveSequence.ToArray());
//                 while (!Finished)
//                 {
//                     Move(new Tetris.DegreesOfFreedom[] { Tetris.DegreesOfFreedom.Down });
//                     Thread.Sleep(10);
//                 }
//
//                 //todo:  do down movements
//                 //todo:  do moves
//             }
//
//
//             //foreach (var t in k)
//             //{
//             //    var z = Constants.Scatter(t);
//             //}
//
//
//             //Move(new Tetris.DegreesOfFreedom[] { });
//             //int cursor = -1;
//             //while (!Finished)
//             //{
//             //    cursor++;
//             //switch (index_g)
//             //{
//             //    case 0:
//             //        Move(Constants.MvDown);
//             //        break;
//             //    case 1:
//             //        Move(Constants.MvLeft);
//             //        break;
//             //    case 2:
//             //        Move(Constants.MvRight);
//             //        break;
//             //}
//             //}
//
//
//             //while (!Finished)
//             //{
//             //    Move(NextRandomMove);
//             //}
//         }
//
//         void r_onFinished(Runtime r, float TotalScore)
//         {
//             bool info = false;
//             info = true;//turn on information
//             if (Finished) return;//should never happen
//             if (runtimes.Where(k => k.Finished).Count() != runtimes.Count)
//             {
//                 if (info)
//                 {
//                     var x = runtimes.Where(k => k.Finished).Count();
//                     var y = runtimes.Where(k => !k.Finished).Count();
//                     var total = x + y;
//                     var ratio = x / total;
//
//                     return;
//                 }
//                 return;
//             }
//             Finished = true;
//
//             Runtime best = null;
//
//             var best1 = runtimes.OrderByDescending(k => k.TotalScore).FirstOrDefault();
//             var best2 = runtimes.OrderByDescending(k => k.PackScore).FirstOrDefault();
//
//
//
//             if (best.TotalScore < 2 && best2.PackScore > 0)
//                 best = best2;
//             else
//                 best = best1;
//
//             //myGame = best.myGame;
//             //sendFinishedEvent(TotalScore);
//
//             if (onFinished != null)
//                 onFinished(best, best.TotalScore);
//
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
//         public float TotalScore = 0;
//         public bool Finished = false;
//         public bool Defaulted = false;
//         public delegate void FinishedDelegate(Runtime r, float TotalScore);
//         public event FinishedDelegate onFinished;
//         private void sendFinishedEvent(float score)
//         {
//             if (onFinished != null)
//                 onFinished(this, score);
//         }
//     }
// }


// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading;
// using System.Threading.Tasks;
//
// namespace nourish.tris
// {
//     class Zeta : ai, IDisposable
//     {
//
//         public bool TreeMode = false;
//
//         public delegate BoardQueryResponse PeekBoardDelegate();
//         public event PeekBoardDelegate onBoardQuery;
//         private BoardQueryResponse GetBoard()
//         {
//             if (onBoardQuery != null)
//             {
//                 return onBoardQuery();
//             }
//             else return new BoardQueryResponse();
//         }
//         public void Dispose()
//         {
//             if (TrainOfThought != null)
//                 try { TrainOfThought.Abort(); }
//                 catch { }
//             foreach (var r in Games)
//                 try { r.Dispose(); }
//                 catch { }
//         }
//         public void thoughts()
//         {
//
//             if (!TreeMode)
//             {
//                 while (true)
//                 {
//                     Thread.Sleep(50);
//                     var board = GetBoard();
//                     if (board.APM < targetAPM)
//                     {
//                         sendMoveEvent(NextRandomMove);
//                     }
//                 }
//             }
//             else
//             {
//                 while (true)
//                 {
//                     //run the root runtime
//                     var board = GetBoard();
//                     var r = new Runtime(GameSave.FromString(board.GameAsString), board.GameAsString);
//                     r.onFinished += r_onFinished;
//                     r.Run();
//
//                     Thread.Sleep(100);
//
//                     while (true)
//                     {
//                         Thread.Sleep(100);
//
//                         if (currentMoveSequence != null)
//                         {
//                             bool changed = false;
//                             var brd = GetBoard();
//                             brd.Game.Tetris.onTetrisEvent += new Tetris.TetrisEventDelegate(delegate(Tetris.TetrisEvent ev) { changed = true; });
//                             foreach (var mv in currentMoveSequence)
//                             {
//                                 if (changed) break;
//                                 sendMoveEvent(mv);
//                                 Thread.Sleep(200);
//                             }
//                             while (!changed)
//                                 Thread.Sleep(100);
//                             currentMoveSequence = null;
//                             r.killRuntimes();
//                             r.Dispose();
//                         }
//
//                     }
//                 }
//
//                 //var bestMoves = Games.Where(k => k.Finished && !k.Defaulted).OrderByDescending(k => k.XS).FirstOrDefault();
//
//                 //DateTime cutoff = DateTime.Now - new TimeSpan(0, 0, 3);
//                 //Games.ForEach(k => k.Dispose());
//                 //var oldGames = Games.Where(k => k.WhenStarted < cutoff);
//                 //foreach (var og in oldGames) og.Dispose();
//                 //Games.RemoveAll(j => j.WhenStarted < cutoff);
//                 ////Games.RemoveAll(k => k.Finished);
//                 ////Games.RemoveAll(k => k.MoveHistory.Count > 1000);
//                 //var board = GetBoard();
//                 //while (Games.Count < Environment.ProcessorCount * 8)
//                 //{
//                 //    var r = new Runtime(GameSave.FromString(board.GameAsString), board.GameAsString);
//                 //    //var r = new Runtime(GetBoard().Game);
//                 //    //r.Move(NextRandomMove);
//                 //    //r.onFinished += r_onFinished;
//                 //    r.Run();
//                 //    Games.Add(r);
//                 //}
//                 //if (bestMoves != null)
//                 //{
//                 //    foreach (var move in bestMoves.MoveHistory)
//                 //    {
//                 //        sendMoveEvent(move);
//                 //        Thread.Sleep(50);
//                 //    }
//                 //}
//
//                 ////if (winner != null)
//                 ////{
//                 ////    if (winner.MoveHistory.Count > winnerMoveIndex)
//                 ////    {
//
//                 ////        while (winner.MoveHistory.Count > winnerMoveIndex)
//                 ////        {
//                 ////            sendMoveEvent(winner.MoveHistory[winnerMoveIndex]);
//                 ////            winnerMoveIndex++;
//                 ////            Thread.Sleep(50);
//                 ////        }
//
//                 ////    }
//                 ////    else
//                 ////    {
//                 ////        winner = null;
//                 ////    }
//                 ////}
//                 //Thread.Sleep(50);
//                 ////var t = from item in Games where item.Finished || item.MoveHistory.Count > 20 select item;
//                 ////if (t.Count() > 50)
//                 ////{
//                 ////    //try to extract a move set
//                 ////    var y = t.OrderByDescending(k => k.TotalScore).FirstOrDefault();
//                 ////    var maxScore = y.TotalScore;
//
//                 ////    if (maxScore == 0)
//                 ////    {
//                 ////        var g = t.OrderByDescending(k => k.PackScore).FirstOrDefault();
//                 ////        sendMoveEvent(g.MoveHistory[0]);
//                 ////    }
//                 ////    else
//                 ////    {
//                 ////        sendMoveEvent(y.MoveHistory[0]);
//                 ////    }
//                 ////    Games = new List<Runtime>();
//                 ////}
//
//             }
//         }
//         private int winnerMoveIndex = 0;
//         private Tetris.DegreesOfFreedom[] currentMoveSequence = null;
//         void r_onFinished(Runtime r, float TotalScore)
//         {
//             //if (winner == null)
//             //    winner = r;
//             //else
//             //    if (winner.TotalScore > r.TotalScore || winner.XS > r.XS)
//             //        winner = r;
//
//
//             //todo: process movements
//
//             currentMoveSequence = r.guess.MoveSequence.ToArray();
//
//         }
//         private List<Runtime> Games = new List<Runtime>();
//
//
//         private Tetris.DegreesOfFreedom NextRandomMove
//         {
//             get
//             {
//                 while (true)
//                 {
//                     var values = Enum.GetValues(typeof(Tetris.DegreesOfFreedom));
//                     Tetris.DegreesOfFreedom g = (Tetris.DegreesOfFreedom)values.GetValue(random.Next(values.Length));
//                     if (g == Tetris.DegreesOfFreedom.Down ||
//                         g == Tetris.DegreesOfFreedom.Hold ||
//                         g == Tetris.DegreesOfFreedom.Left ||
//                         g == Tetris.DegreesOfFreedom.Right ||
//                         g == Tetris.DegreesOfFreedom.Spin)
//                         return g;
//                 }
//             }
//         }
//         private Random random = null;
//         private double targetAPM = 1200;
//         public Zeta()
//         {
//             random = new Random();
//             TrainOfThought = new Thread(new ThreadStart(thoughts));
//             TrainOfThought.Start();
//         }
//         public delegate void trySomethingDelegate(Tetris.DegreesOfFreedom move);
//         public event trySomethingDelegate onMove;
//         private void sendMoveEvent(Tetris.DegreesOfFreedom movement)
//         {
//             if (onMove != null) onMove(movement);
//         }
//         private Thread TrainOfThought = null;
//     }
// }


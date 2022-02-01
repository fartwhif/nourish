using System;
using System.Text;
using System.Threading;
using nourish.shuf;
using nourish.tris;

#pragma warning disable 162

namespace nourish
{
    internal static class ConsoleMain
    {
        private static Communication _communication;

        private static bool _runMainLoop = true;

        private static int Main2(string[] args)
        {
            var mf = new GameOfTris();
            mf.GameLoop();
            return 0;

            //Communication.TestCrypto();
            // ReSharper disable once HeuristicUnreachableCode
            Console.Write("Please type your name and strike [ENTER] > ");
            var myName = Console.ReadLine();
            var th = new Thread(MainLoop);
            th.Start(myName);
            while (_runMainLoop)
            {
                Console.WriteLine();
                Console.Write("> ");
                var toSend = Console.ReadLine();
                if (toSend != null && toSend.StartsWith("/"))
                    try
                    {
                        Command(toSend.Substring(1));
                    }
                    catch (Exception ex)
                    {
                        Log(ex.Message);
                    }
                else
                    _communication.Send(toSend);
            }

            return 0;
        }

        private static void Command(string rawCmd)
        {
            var noArgs = rawCmd.ToLower().Trim();
            if (rawCmd.ToLower().StartsWith("c"))
                _communication.Connect("127.0.0.1");
            // if (rawCmd.ToLower().StartsWith("c ") && rawCmd.Length > 2)
            // {
            //     var ipAddr = rawCmd.Substring(2).Trim();
            //     if (!string.IsNullOrWhiteSpace(ipAddr))
            //     {
            //         _communication.Connect(ipAddr);
            //     }
            // }
            else
                switch (noArgs)
                {
                    case "l":
                        _communication.Listen();
                        break;
                    case "x":
                        _runMainLoop = false;
                        break;
                    case "k":
                        var g = new Game();
                        g.Weave();
                        break;
                }
        }


        private static void MainLoop(object myNameObj)
        {
            var myNameStr = (string) myNameObj;
            _communication = new Communication(myNameStr);
            _communication.OnDataInbound += CommunicationOnOnDataInbound;
            while (_runMainLoop)
            {
                Thread.Sleep(100);
                try
                {
                    _communication.PollInbound();
                }
                catch (Exception ex)
                {
                    Log(ex.ToString());
                }
            }
        }

        private static void CommunicationOnOnDataInbound(ActualPeer remote, byte[] data)
        {
            Log(Encoding.UTF8.GetString(data), remote.InitialData.Address.Name);
        }

        private static void Log(string what, string prefix = "")
        {
            var whatSplit = what.Replace("\r\n", "\n").Split("\n");
            if (!string.IsNullOrWhiteSpace(prefix)) prefix = $"{prefix} > ";

            foreach (var line in whatSplit) Console.WriteLine($"{DateTime.Now:MMM-dd ddd HH:mm:ss.f} > {prefix}{what}");
        }
    }
}
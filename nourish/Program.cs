using ElectronNET.API;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace nourish
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        // private static void JoyConMgrOnOnJoyConEvent(JoyConManager.JoyConEvent evt)
        // {
        //     if (evt.ConAxis != null)
        //         Console.WriteLine($"CON: {evt.ConAxis}");
        //     else if (evt.ConButton != null)
        //         Console.WriteLine($"CON: {evt.ConButton}");
        // }

        // public static IHostBuilder CreateHostBuilder(string[] args) =>
        //     Host.CreateDefaultBuilder(args)
        //         .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); });
        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder
                        // Use Electron Registration
                        .UseElectron(args)
                        .UseStartup<Startup>();
                });
        }
    }
}
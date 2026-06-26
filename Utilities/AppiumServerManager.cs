using System.Diagnostics;
using System.Net.Sockets;
using System.Threading;

namespace AppiumCSharpFramework.Utilities
{
    public static class AppiumServerManager
    {
        private static Process? process;


        public static void StartServer()
        {
            if (IsServerRunning())
                return;

            process = new Process();
           
            process.StartInfo.FileName = "cmd.exe";
            process.StartInfo.Arguments = "/c appium";

            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;

            process.Start();

            for (int i = 0; i < 30; i++)
            {
                if (IsServerRunning())
                {
                    Console.WriteLine("Appium Server Started.");
                    return;
                }

                Thread.Sleep(1000);
            }

            throw new Exception("Appium Server failed to start.");
        }

        public static void StopServer()
        {
            try
            {
                if (process != null && !process.HasExited)
                {
                    process.Kill();
                    process.WaitForExit();
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        private static bool IsServerRunning()
        {
            try
            {
                using var client = new TcpClient();
                client.Connect("127.0.0.1", 4723);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
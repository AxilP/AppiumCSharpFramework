using System.Diagnostics;
using System.Threading;

namespace AppiumCSharpFramework.Utilities
{
    public static class EmulatorManager
    {
        private const string EmulatorPath =
            @"C:\Users\axil\AppData\Local\Android\Sdk\emulator\emulator.exe";

        private const string AdbPath =
            @"C:\Users\axil\AppData\Local\Android\Sdk\platform-tools\adb.exe";

        private const string EmulatorName = "Pixel_7";

        public static void StartEmulator()
        {
            if (IsEmulatorRunning())
            {
                Console.WriteLine("Emulator already running.");
                return;
            }

            Console.WriteLine("Starting Android Emulator...");

            Process.Start(new ProcessStartInfo
            {
                FileName = EmulatorPath,
                Arguments = $"-avd {EmulatorName}",
                UseShellExecute = true,
                CreateNoWindow = false
            });

            Console.WriteLine("Waiting for emulator boot...");

            for (int i = 0; i < 180; i++)
            {
                if (IsEmulatorRunning())
                {
                    Console.WriteLine("Emulator detected.");

                    if (IsBootCompleted())
                    {
                        Console.WriteLine("Emulator boot completed.");
                        return;
                    }
                }

                Thread.Sleep(2000);
            }

            throw new Exception("Emulator failed to boot.");
        }

        private static bool IsEmulatorRunning()
        {
            var process = new Process();

            process.StartInfo.FileName = AdbPath;
            process.StartInfo.Arguments = "devices";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            string output = process.StandardOutput.ReadToEnd();

            process.WaitForExit();

            return output.Contains("emulator-");
        }

        private static bool IsBootCompleted()
        {
            var process = new Process();

            process.StartInfo.FileName = AdbPath;
            process.StartInfo.Arguments =
                "shell getprop sys.boot_completed";

            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            string output = process.StandardOutput.ReadToEnd().Trim();

            process.WaitForExit();

            return output == "1";
        }
    }
}
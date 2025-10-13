using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace ps_automate1
{
    class Program
    {
        static void Main(string[] args)
        {
            string logPath = @"C:\Temp\edge_launch.log";
            try
            {
                // 1️⃣ Extract TargetURL
                string targetUrl = "";
                foreach (var arg in args)
                {
                    if (arg.StartsWith("TargetURL=", StringComparison.OrdinalIgnoreCase))
                    {
                        targetUrl = arg.Substring("TargetURL=".Length).Trim('"');
                        break;
                    }
                }

                if (string.IsNullOrEmpty(targetUrl))
                {
                    File.AppendAllText(logPath, $"{DateTime.Now}: No TargetURL found.\r\n");
                    return;
                }

                // 2️⃣ Use Session ID for unique profile & port
                int sessionId = Process.GetCurrentProcess().SessionId;
                string baseProfileDir = @"C:\Temp\EdgeProfiles";
                string sessionProfileDir = Path.Combine(baseProfileDir, $"Session_{sessionId}");
                Directory.CreateDirectory(sessionProfileDir);

                int driverPort = 17500 + sessionId;

                // 3️⃣ Start msedgedriver
                string driverPath = @"C:\Program Files\BeyondTrust\pbpsmon\msedgedriver.exe";
                var driverStart = new ProcessStartInfo
                {
                    FileName = driverPath,
                    Arguments = $"--port={driverPort}",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                File.AppendAllText(logPath, $"{DateTime.Now}: Launching msedgedriver on port {driverPort}\r\n");
                var driverProc = Process.Start(driverStart);

                Thread.Sleep(1000); // let it bind to the port

                // 4️⃣ Launch Edge
                string edgeArgs =
                    $"--inprivate " +
                    $"--user-data-dir=\"{sessionProfileDir}\" " +
                    $"--remote-debugging-port={driverPort} " +
                    $"\"{targetUrl}\"";

                var edgeStart = new ProcessStartInfo
                {
                    FileName = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                    Arguments = edgeArgs,
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Normal
                };

                File.AppendAllText(logPath, $"{DateTime.Now}: Launching Edge with args: {edgeArgs}\r\n");
                Process.Start(edgeStart);

                // 5️⃣ Kill msedgedriver right after launching Edge
                if (driverProc != null && !driverProc.HasExited)
                {
                    Thread.Sleep(500); // short buffer so Edge is definitely up
                    try
                    {
                        driverProc.Kill();
                        File.AppendAllText(logPath, $"{DateTime.Now}: msedgedriver killed after Edge launch.\r\n");
                    }
                    catch (Exception ex)
                    {
                        File.AppendAllText(logPath, $"{DateTime.Now}: Failed to kill msedgedriver: {ex}\r\n");
                    }
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(@"C:\Temp\edge_launch.log", $"{DateTime.Now}: Exception - {ex}\r\n");
            }
        }
    }
}

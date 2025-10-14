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
                // Extract TargetURL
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

                // Prepare session-specific profile and port
                int sessionId = Process.GetCurrentProcess().SessionId;
                string baseProfileDir = @"C:\Temp\EdgeProfiles";
                string sessionProfileDir = Path.Combine(baseProfileDir, $"Session_{sessionId}");
                Directory.CreateDirectory(sessionProfileDir);

                int driverPort = 17500 + sessionId;

                // Start msedgedriver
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
                Thread.Sleep(1000);

                // Launch Edge
                string edgeArgs =
                    $"--inprivate " +
                    $"--user-data-dir=\"{sessionProfileDir}\" " +
                    $"--remote-debugging-port={driverPort} " +
                    $"\"{targetUrl}\"";

                var edgeStart = new ProcessStartInfo
                {
                    FileName = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                    Arguments = edgeArgs,
                    UseShellExecute = false,
                    RedirectStandardOutput = false,
                    RedirectStandardError = false,
                    CreateNoWindow = true
                };

                File.AppendAllText(logPath, $"{DateTime.Now}: Launching Edge with args: {edgeArgs}\r\n");
                var edgeProc = Process.Start(edgeStart);

                // Kill msedgedriver shortly after Edge starts
                if (driverProc != null && !driverProc.HasExited)
                {
                    Thread.Sleep(500);
                    try
                    {
                        driverProc.Kill();
                        File.AppendAllText(logPath, $"{DateTime.Now}: msedgedriver killed.\r\n");
                    }
                    catch (Exception ex)
                    {
                        File.AppendAllText(logPath, $"{DateTime.Now}: Failed to kill msedgedriver: {ex}\r\n");
                    }
                }

                // When Edge is closed, delete the session profile
                if (edgeProc != null)
                {
                    edgeProc.EnableRaisingEvents = true;
                    edgeProc.Exited += (s, e) =>
                    {
                        try
                        {
                            if (Directory.Exists(sessionProfileDir))
                            {
                                Directory.Delete(sessionProfileDir, true);
                                File.AppendAllText(logPath, $"{DateTime.Now}: Deleted session profile {sessionProfileDir} after Edge closed.\r\n");
                            }
                        }
                        catch (Exception ex)
                        {
                            File.AppendAllText(logPath, $"{DateTime.Now}: Failed to delete session profile after Edge closed: {ex}\r\n");
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(@"C:\Temp\edge_launch.log", $"{DateTime.Now}: Exception - {ex}\r\n");
            }
        }
    }
}

// ProcessHunt CTF 2.0 - Worker Process
// This is a harmless background process that runs during the challenge.
// It appears in Task Manager with a fictional game-related name.
// It does nothing malicious - just stays alive until the challenge ends or it's terminated.

using System;
using System.Diagnostics;
using System.Threading;

namespace ProcessHuntCTF.Worker
{
    internal class Program
    {
        private static readonly CancellationTokenSource _cancellationTokenSource = new();
        private static readonly ManualResetEvent _shutdownEvent = new(false);

        static void Main(string[] args)
        {
            // Parse command line arguments
            var challengeId = GetArgument(args, "--challenge-id");
            var durationMinutes = GetArgumentAsInt(args, "--duration", 15);
            
            Console.Title = "ProcessHunt CTF Worker";
            
            // Set up signal handlers for graceful shutdown
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                _cancellationTokenSource.Cancel();
            };

            AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
            {
                _cancellationTokenSource.Cancel();
            };

            try
            {
                // Log startup info (only visible if run from console)
                Log($"Worker started - Challenge: {challengeId ?? "unknown"}, Duration: {durationMinutes} min");
                Log($"Process ID: {Environment.ProcessId}");
                Log($"Working Directory: {Environment.CurrentDirectory}");

                // Calculate end time
                var endTime = DateTime.UtcNow.AddMinutes(durationMinutes);
                
                // Main loop - just stay alive and do harmless work
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    var remaining = endTime - DateTime.UtcNow;
                    
                    if (remaining <= TimeSpan.Zero)
                    {
                        Log("Challenge duration expired, shutting down");
                        break;
                    }

                    // Do some harmless simulated work
                    SimulateWork();
                    
                    // Sleep for a bit to not consume CPU
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                Log($"Worker error: {ex.Message}");
            }
            finally
            {
                Log("Worker shutting down");
                _shutdownEvent.Set();
            }

            // Wait a moment for any final logs
            Thread.Sleep(500);
        }

        private static void SimulateWork()
        {
            // Harmless simulated work - just some math operations
            // This makes the process look like it's doing something in Task Manager
            var random = new Random();
            double result = 0;
            
            for (int i = 0; i < 1000; i++)
            {
                result += Math.Sin(random.NextDouble()) * Math.Cos(random.NextDouble());
            }
            
            // Prevent optimization
            if (result < -1000000)
            {
                Console.WriteLine("Impossible condition");
            }
        }

        private static void Log(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            Console.WriteLine($"[{timestamp}] {message}");
        }

        private static string? GetArgument(string[] args, string name)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i].Equals(name, StringComparison.OrdinalIgnoreCase))
                    return args[i + 1];
            }
            return null;
        }

        private static int GetArgumentAsInt(string[] args, string name, int defaultValue)
        {
            var value = GetArgument(args, name);
            if (int.TryParse(value, out var result))
                return result;
            return defaultValue;
        }
    }
}

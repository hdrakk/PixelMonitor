using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;

namespace PixelMonitor
{
    class Program
    {
        private static bool isRunning = true;
        private static readonly object lockObj = new object();

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║      Pixel Monitor Application      ║");
            Console.WriteLine("║         Version 1.0.0              ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.WriteLine();

            try
            {
                Console.WriteLine("Initializing Pixel Monitor...");
                var monitor = new PixelMonitorService();

                Console.WriteLine("Starting monitoring service...");
                var monitoringTask = monitor.StartMonitoringAsync();

                Console.WriteLine("Press 'Q' to quit the application.");
                Console.WriteLine();

                while (isRunning)
                {
                    var key = Console.ReadKey(true);
                    if (key.KeyChar == 'q' || key.KeyChar == 'Q')
                    {
                        isRunning = false;
                        Console.WriteLine("\nShutting down...");
                    }
                }

                Task.WaitAll(monitoringTask);
                Console.WriteLine("Pixel Monitor stopped successfully.");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.ResetColor();
                Environment.Exit(1);
            }
        }
    }

    /// <summary>
    /// Pixel Monitor Service - Monitors display pixels in real-time
    /// </summary>
    public class PixelMonitorService
    {
        private const int MonitoringIntervalMs = 100;
        private CancellationTokenSource cancellationTokenSource;
        private Bitmap lastFrameCapture;

        public PixelMonitorService()
        {
            cancellationTokenSource = new CancellationTokenSource();
        }

        public async Task StartMonitoringAsync()
        {
            try
            {
                await Task.Run(() => MonitorPixels(cancellationTokenSource.Token));
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Monitoring task was cancelled.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in monitoring service: {ex.Message}");
            }
        }

        private void MonitorPixels(CancellationToken cancellationToken)
        {
            int frameCount = 0;
            var stopwatch = Stopwatch.StartNew();

            Console.WriteLine("Pixel monitoring is now active.");
            Console.WriteLine();

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // Capture current screen state
                    CaptureScreenPixels();

                    frameCount++;

                    // Display monitoring statistics every 10 frames
                    if (frameCount % 10 == 0)
                    {
                        double elapsedSeconds = stopwatch.Elapsed.TotalSeconds;
                        double fps = frameCount / elapsedSeconds;
                        Console.WriteLine($"[MONITOR] Frame: {frameCount} | FPS: {fps:F2} | Uptime: {stopwatch.Elapsed:hh\\:mm\\:ss}");
                    }

                    Thread.Sleep(MonitoringIntervalMs);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during pixel capture: {ex.Message}");
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"\nMonitoring stopped. Total frames processed: {frameCount}");
        }

        private void CaptureScreenPixels()
        {
            try
            {
                // Get primary screen dimensions
                int screenWidth = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
                int screenHeight = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;

                // Create a new bitmap for screen capture
                using (Bitmap bitmap = new Bitmap(screenWidth, screenHeight))
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        // Capture the primary screen
                        graphics.CopyFromScreen(0, 0, 0, 0, new Size(screenWidth, screenHeight));

                        // Analyze captured pixels
                        AnalyzePixels(bitmap);

                        // Store for comparison
                        lastFrameCapture = new Bitmap(bitmap);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to capture screen pixels: {ex.Message}");
            }
        }

        private void AnalyzePixels(Bitmap bitmap)
        {
            if (bitmap == null) return;

            try
            {
                // Sample pixels at regular intervals to reduce processing
                int sampleRate = 50;
                int pixelCount = 0;
                int redPixels = 0;
                int greenPixels = 0;
                int bluePixels = 0;

                for (int y = 0; y < bitmap.Height; y += sampleRate)
                {
                    for (int x = 0; x < bitmap.Width; x += sampleRate)
                    {
                        try
                        {
                            Color pixel = bitmap.GetPixel(x, y);
                            pixelCount++;

                            // Categorize pixels by dominant color
                            if (pixel.R > pixel.G && pixel.R > pixel.B)
                                redPixels++;
                            else if (pixel.G > pixel.R && pixel.G > pixel.B)
                                greenPixels++;
                            else if (pixel.B > pixel.R && pixel.B > pixel.G)
                                bluePixels++;
                        }
                        catch { }
                    }
                }

                // Optional: Log color distribution (commented out for performance)
                // Console.WriteLine($"Pixel Analysis - Red: {redPixels}, Green: {greenPixels}, Blue: {bluePixels}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error analyzing pixels: {ex.Message}");
            }
        }

        public void StopMonitoring()
        {
            cancellationTokenSource?.Cancel();
        }
    }
}

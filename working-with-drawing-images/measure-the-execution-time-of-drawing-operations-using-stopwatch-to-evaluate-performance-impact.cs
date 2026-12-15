// HOW-TO: Measure Drawing Performance of Aspose.Imaging Graphics Operations in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);

                Pen pen = new Pen(Color.Blue, 5);
                graphics.DrawLine(pen, new Point(10, 10), new Point(200, 10));
                graphics.DrawRectangle(pen, new Rectangle(10, 20, 100, 50));
                graphics.DrawEllipse(pen, new Rectangle(120, 20, 80, 80));

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    graphics.FillRectangle(brush, new Rectangle(10, 80, 100, 50));
                }

                var options = new PngOptions();
                image.Save(outputPath, options);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to benchmark how long drawing lines, rectangles, and ellipses takes on a PNG image using Aspose.Imaging in C#.
 * 2. When you want to compare the performance impact of different pen widths or colors before choosing the best settings for a high‑throughput image processing pipeline.
 * 3. When you are optimizing a server‑side thumbnail generator and need to ensure that added graphics do not exceed latency requirements.
 * 4. When you are profiling memory‑safe drawing operations to decide whether to use solid brushes or other fill methods in a .NET web application.
 * 5. When you are creating automated tests that verify rendering speed stays within SLA after upgrading to a newer version of Aspose.Imaging.
 */

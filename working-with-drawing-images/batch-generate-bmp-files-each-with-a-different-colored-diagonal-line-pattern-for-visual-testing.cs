// HOW-TO: Create Multiple BMP Images with Colored Diagonal Lines in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);
            int width = 200;
            int height = 200;
            var colorInfos = new List<(Color color, string name)>
            {
                (Color.Red, "red"),
                (Color.Green, "green"),
                (Color.Blue, "blue"),
                (Color.Yellow, "yellow"),
                (Color.Magenta, "magenta"),
                (Color.Cyan, "cyan"),
                (Color.Black, "black"),
                (Color.White, "white")
            };
            foreach (var info in colorInfos)
            {
                string fileName = $"diagonal_{info.name}.bmp";
                string outputPath = Path.Combine(outputDir, fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                Source source = new FileCreateSource(outputPath, false);
                BmpOptions options = new BmpOptions() { Source = source };
                using (RasterImage canvas = (RasterImage)Image.Create(options, width, height))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.Clear(Color.White);
                    Pen pen = new Pen(info.color, 5);
                    graphics.DrawLine(pen, new Point(0, 0), new Point(width - 1, height - 1));
                    canvas.Save();
                }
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
 * 1. When you need a set of BMP test images showing different colored diagonal lines to verify rendering pipelines.
 * 2. When generating placeholder graphics for UI components that require distinct color markers for debugging.
 * 3. When creating sample assets for automated image comparison tests in a CI/CD workflow.
 * 4. When producing simple visual patterns to calibrate display hardware or color profiles.
 * 5. When preparing educational material that demonstrates drawing primitives with Aspose.Imaging in C#.
 */

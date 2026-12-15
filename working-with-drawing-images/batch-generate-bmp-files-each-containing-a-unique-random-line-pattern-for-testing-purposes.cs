// HOW-TO: Generate Multiple Random Line BMP Images in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);
            int imageCount = 10;
            int width = 200;
            int height = 200;
            Random rand = new Random();

            for (int i = 0; i < imageCount; i++)
            {
                string outputPath = Path.Combine(outputFolder, $"image_{i + 1}.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                Source source = new FileCreateSource(outputPath, false);
                BmpOptions options = new BmpOptions() { Source = source };

                using (RasterImage canvas = (RasterImage)Image.Create(options, width, height))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.Clear(Color.White);

                    int lineCount = 5 + rand.Next(6);
                    for (int l = 0; l < lineCount; l++)
                    {
                        int x1 = rand.Next(width);
                        int y1 = rand.Next(height);
                        int x2 = rand.Next(width);
                        int y2 = rand.Next(height);
                        Color lineColor = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
                        Pen pen = new Pen(lineColor);
                        graphics.DrawLine(pen, x1, y1, x2, y2);
                    }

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
 * 1. When you need a set of BMP files with varied line patterns to stress‑test image rendering pipelines or benchmark drawing performance.
 * 2. When creating synthetic training data for computer‑vision models that require simple line‑based graphics in BMP format.
 * 3. When generating placeholder graphics for UI prototypes where each image must display a unique random design.
 * 4. When automating unit tests for image‑processing algorithms that must handle different line counts, colors, and positions.
 * 5. When populating a folder with sample BMP assets for documentation, demos, or quality‑assurance checks of file‑handling code.
 */

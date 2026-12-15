// HOW-TO: Create BMP Image With Random Colored Lines In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "output.bmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath);
            int width = 800;
            int height = 600;
            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);
                Random rand = new Random();
                int lineCount = 20;
                for (int i = 0; i < lineCount; i++)
                {
                    Color lineColor = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
                    int penWidth = rand.Next(1, 6);
                    Pen pen = new Pen(lineColor, penWidth);
                    int x1 = rand.Next(width);
                    int y1 = rand.Next(height);
                    int x2 = rand.Next(width);
                    int y2 = rand.Next(height);
                    graphics.DrawLine(pen, x1, y1, x2, y2);
                }
                image.Save();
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
 * 1. When you need to generate a placeholder BMP file with a white canvas and a set of randomly colored lines for testing image rendering pipelines.
 * 2. When you want to programmatically create a simple abstract art pattern in BMP format for use in UI mockups or design prototypes.
 * 3. When you need to produce a BMP background with random line noise to simulate texture or visual distortion in game development assets.
 * 4. When you are building a diagnostic tool that visualizes random line data on a BMP image to verify graphics drawing functions of Aspose.Imaging.
 * 5. When you require an automated way to generate BMP charts with randomly colored line segments for unit tests of image processing algorithms.
 */

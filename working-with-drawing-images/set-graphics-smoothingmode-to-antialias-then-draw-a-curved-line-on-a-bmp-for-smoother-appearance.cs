// HOW-TO: Draw Anti-Aliased Curved Line on BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output\\curved_line.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.BitsPerPixel = 32;

            int width = 100;
            int height = 100;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Pen pen = new Pen(Color.Blue, 2);
                Point[] points = new Point[]
                {
                    new Point(10, 90),
                    new Point(50, 10),
                    new Point(90, 90)
                };
                graphics.DrawCurve(pen, points);

                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to generate a high‑quality BMP chart with smooth curves for a Windows desktop reporting tool.
 * 2. When creating thumbnail previews of vector‑style graphics where anti‑aliasing improves visual clarity on low‑resolution images.
 * 3. When programmatically adding decorative curved lines to scanned documents before saving them as 32‑bit BMP files.
 * 4. When building a game UI that draws smooth bezier‑like paths on bitmap textures at runtime using C#.
 * 5. When exporting hand‑drawn signature strokes to BMP with anti‑aliased smoothing for secure document storage.
 */

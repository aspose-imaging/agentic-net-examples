// HOW-TO: Create BMP Image with Overlapping Transparent Circles in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            Source outputSource = new FileCreateSource(outputPath, false);
            BmpOptions bmpOptions = new BmpOptions() { Source = outputSource };

            int width = 400;
            int height = 400;

            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                using (SolidBrush brush1 = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    graphics.FillEllipse(brush1, 50, 50, 200, 200);
                }

                using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(128, 0, 255, 0)))
                {
                    graphics.FillEllipse(brush2, 150, 100, 200, 200);
                }

                using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                {
                    graphics.FillEllipse(brush3, 100, 150, 200, 200);
                }

                canvas.Save();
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
 * 1. When you need to generate a BMP file that visualizes layered data using semi‑transparent circles for a simple depth illustration.
 * 2. When you want to programmatically create a background image with colored, overlapping shapes for UI placeholders or game assets in a .NET application.
 * 3. When you must produce a high‑resolution bitmap chart showing intersecting regions, such as Venn diagrams, with adjustable opacity.
 * 4. When you are building a reporting tool that adds decorative, translucent circles to a BMP canvas to highlight key metrics.
 * 5. When you require an automated way to render overlapping colored circles for testing image‑processing algorithms that handle alpha blending in BMP files.
 */

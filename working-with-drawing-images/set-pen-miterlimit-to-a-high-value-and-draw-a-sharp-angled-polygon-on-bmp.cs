// HOW-TO: Create Sharp Polygon BMP with High Pen Miter Limit in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/sharp_polygon.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, 500, 500))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Black, 5);
                pen.MiterLimit = 20;

                Point[] points = new Point[]
                {
                    new Point(250, 50),
                    new Point(260, 200),
                    new Point(400, 210),
                    new Point(280, 300),
                    new Point(320, 450),
                    new Point(250, 350),
                    new Point(180, 450),
                    new Point(220, 300),
                    new Point(100, 210),
                    new Point(240, 200)
                };

                graphics.DrawPolygon(pen, points);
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
 * 1. When you need to generate a BMP illustration of a complex, sharp‑angled shape for a technical diagram or UI asset.
 * 2. When you want to ensure crisp corners on thin lines by increasing the pen’s miter limit while drawing polygons programmatically.
 * 3. When you are creating batch‑processed bitmap thumbnails that require precise polygon outlines without beveling artifacts.
 * 4. When you need to export custom vector‑style graphics to BMP format for legacy systems that only accept raster images.
 * 5. When you are testing Aspose.Imaging’s drawing API to verify that high‑miter limits preserve sharp angles in generated images.
 */

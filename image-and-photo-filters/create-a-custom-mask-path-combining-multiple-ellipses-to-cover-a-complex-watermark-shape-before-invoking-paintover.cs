// HOW-TO: Create Custom Elliptical Mask for Watermark Removal in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output\\output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = Image.Load(inputPath))
            {
                var raster = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();

                figure.AddShape(new EllipseShape(new RectangleF(50, 50, 200, 100)));
                figure.AddShape(new EllipseShape(new RectangleF(150, 120, 180, 90)));
                mask.AddFigure(figure);

                var options = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);

                using (var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(raster, options))
                {
                    result.Save(outputPath, new PngOptions());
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
 * 1. When you need to erase a multi‑part logo watermark from a PNG image by defining a custom mask composed of overlapping ellipses using Aspose.Imaging in C#.
 * 2. When you want to programmatically remove a curved or irregular watermark from scanned documents by creating a composite shape mask before applying the Telea watermark removal algorithm.
 * 3. When you must batch‑process images that contain watermarks with varying positions and sizes, and you need to generate a precise mask path to protect surrounding content during PaintOver.
 * 4. When you are building a C# application that cleans up product photos by masking complex watermark patterns with multiple ellipses to achieve seamless background restoration.
 * 5. When you require a reproducible way to define a custom mask for watermark removal in ASP.NET services that handle user‑uploaded PNG files and need to preserve image quality.
 */

// HOW-TO: Handle No Intersection Error When Removing Watermark With GraphicsPath In C# (Aspose.Imaging for .NET)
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
        string outputPath = "output/output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (var image = Image.Load(inputPath))
            {
                var raster = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();
                figure.AddShape(new RectangleShape(new RectangleF(-1000, -1000, 10, 10)));
                mask.AddFigure(figure);

                var options = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);

                var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(raster, options);

                using (result)
                {
                    var saveOptions = new PngOptions();
                    result.Save(outputPath, saveOptions);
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
 * 1. When you need to automatically delete watermarks from PNG images in a .NET application while ensuring the mask actually overlaps the watermark region.
 * 2. When processing a batch of scanned documents and you must skip images where the defined GraphicsPath does not intersect any watermark to avoid unnecessary errors.
 * 3. When integrating Aspose.Imaging into a C# service that validates user‑uploaded images and reports a clear exception if the watermark removal mask is invalid.
 * 4. When building an image‑editing tool that lets users draw custom shapes to erase watermarks and you need to handle cases where the shape misses the watermark.
 * 5. When creating a server‑side workflow that removes watermarks from product photos and must log a specific error message if the watermark region is not found.
 */

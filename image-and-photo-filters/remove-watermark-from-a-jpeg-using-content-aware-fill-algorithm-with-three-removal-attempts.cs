// HOW-TO: Remove Watermark From JPEG Using Content Aware Fill In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.Shapes;
using Aspose.Imaging.Watermark;
using Aspose.Imaging.Watermark.Options;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output/cleaned.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage rasterImage = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();
                figure.AddShape(new EllipseShape(new RectangleF(50, 50, 200, 200)));
                mask.AddFigure(figure);

                var options = new ContentAwareFillWatermarkOptions(mask)
                {
                    MaxPaintingAttempts = 3
                };

                using (RasterImage result = WatermarkRemover.PaintOver(rasterImage, options))
                {
                    JpegOptions jpegOptions = new JpegOptions();
                    result.Save(outputPath, jpegOptions);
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
 * 1. When you need to automatically erase a logo or text watermark from a JPEG photo before publishing it on a website.
 * 2. When you must process a batch of images and remove circular watermarks using a mask and content‑aware fill algorithm in a .NET application.
 * 3. When you want to preserve image quality while cleaning up scanned documents that contain semi‑transparent watermarks in C#.
 * 4. When you are building a photo‑editing tool that lets users select an area (e.g., an ellipse) and have Aspose.Imaging intelligently fill the region after removing the watermark.
 * 5. When you need to limit the number of painting attempts to avoid excessive processing time while removing watermarks from high‑resolution JPEGs.
 */

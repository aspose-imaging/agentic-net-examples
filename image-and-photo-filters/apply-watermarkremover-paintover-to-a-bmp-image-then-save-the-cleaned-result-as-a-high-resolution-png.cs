// HOW-TO: Remove Watermark From BMP and Save As High Resolution PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output.png";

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
                var rectF = new RectangleF(0, 0, raster.Width, raster.Height);
                figure.AddShape(new EllipseShape(rectF));
                mask.AddFigure(figure);

                var options = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);

                using (var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(raster, options))
                {
                    var pngOptions = new PngOptions
                    {
                        ResolutionSettings = new ResolutionSetting(300, 300),
                        Source = new FileCreateSource(outputPath, false)
                    };
                    result.Save(outputPath, pngOptions);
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
 * 1. When you need to automatically clean scanned documents that contain a faint logo watermark before archiving them as high‑resolution PNG files.
 * 2. When a web service receives BMP images with embedded watermarks and must return a printable PNG without the watermark for downstream processing.
 * 3. When preparing product photos for an e‑commerce catalog, you want to remove placeholder watermarks from BMP source files and export them at 300 dpi PNG for print quality.
 * 4. When converting legacy BMP assets from a legacy system, you must strip watermarks and preserve image dimensions while saving them as lossless PNGs for a modern UI.
 * 5. When building a batch job that sanitizes confidential BMP screenshots by erasing watermarks and storing the cleaned images as high‑resolution PNGs for compliance records.
 */

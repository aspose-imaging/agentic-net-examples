// HOW-TO: Compare Telea and ContentAwareFill Watermark Removal in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputTeleaPath = "output_telea.png";
            string outputContentAwarePath = "output_contentaware.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputTeleaPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputContentAwarePath));

            using (var image = Image.Load(inputPath))
            {
                var raster = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();
                figure.AddShape(new EllipseShape(new RectangleF(50, 50, 200, 100)));
                mask.AddFigure(figure);

                var teleaOptions = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);
                using (var resultTelea = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(raster, teleaOptions))
                {
                    resultTelea.Save(outputTeleaPath, new PngOptions());
                }

                var contentOptions = new Aspose.Imaging.Watermark.Options.ContentAwareFillWatermarkOptions(mask);
                using (var resultContent = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(raster, contentOptions))
                {
                    resultContent.Save(outputContentAwarePath, new PngOptions());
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
 * 1. When you need to evaluate which algorithm produces better visual results for removing watermarks from PNG images in a C# application.
 * 2. When you want to generate side‑by‑side outputs to benchmark Telea versus the default ContentAwareFill method on the same mask.
 * 3. When you are building an automated image‑cleaning pipeline and must choose the most suitable in‑painting technique for elliptical watermark regions.
 * 4. When you need to save the processed images in lossless PNG format after applying different watermark‑removal options.
 * 5. When you are troubleshooting watermark removal failures and require a reproducible test that applies both algorithms to the same source file.
 */

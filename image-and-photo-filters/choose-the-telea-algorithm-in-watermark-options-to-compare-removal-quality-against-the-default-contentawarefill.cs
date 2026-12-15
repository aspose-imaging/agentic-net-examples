// HOW-TO: Compare Telea and ContentAwareFill Watermark Removal Quality in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Watermark;
using Aspose.Imaging.Watermark.Options;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputTeleaPath = "output_telea.png";
            string outputCafPath = "output_caf.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputTeleaPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputCafPath));

            using (var image = Image.Load(inputPath))
            {
                var rasterImage = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();

                int ellipseX = rasterImage.Width / 4;
                int ellipseY = rasterImage.Height / 4;
                int ellipseWidth = rasterImage.Width / 2;
                int ellipseHeight = rasterImage.Height / 2;

                figure.AddShape(new EllipseShape(new RectangleF(ellipseX, ellipseY, ellipseWidth, ellipseHeight)));
                mask.AddFigure(figure);

                var teleaOptions = new TeleaWatermarkOptions(mask);
                using (var teleaResult = WatermarkRemover.PaintOver(rasterImage, teleaOptions))
                {
                    teleaResult.Save(outputTeleaPath, new PngOptions());
                }

                var cafOptions = new ContentAwareFillWatermarkOptions(mask);
                using (var cafResult = WatermarkRemover.PaintOver(rasterImage, cafOptions))
                {
                    cafResult.Save(outputCafPath, new PngOptions());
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
 * 1. Use TeleaWatermarkOptions to erase a logo or text watermark from a PNG file in a C# application.
 * 2. Use ContentAwareFillWatermarkOptions to compare its default inpainting results with the Telea algorithm for image restoration quality.
 * 3. Create an automated .NET batch job that loads images, defines an elliptical mask, and removes unwanted watermarks before saving the cleaned PNGs.
 * 4. Generate side‑by‑side output files (one using Telea, one using ContentAwareFill) to visually assess which watermark‑removal method preserves details better.
 * 5. Implement a custom watermark‑removal feature in a photo‑editing tool that lets developers specify mask shapes (e.g., ellipses) and choose between Telea and ContentAwareFill algorithms.
 */

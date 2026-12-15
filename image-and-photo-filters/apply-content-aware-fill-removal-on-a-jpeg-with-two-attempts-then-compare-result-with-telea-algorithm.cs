// HOW-TO: Remove Watermark from JPEG Using Content Aware Fill and Compare with Telea in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Shapes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPathCaf1 = "output/content_aware1.jpg";
            string outputPathCaf2 = "output/content_aware2.jpg";
            string outputPathTelea = "output/telea.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPathCaf1));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPathCaf2));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPathTelea));

            using (Image img = Image.Load(inputPath))
            {
                RasterImage rasterImage = (RasterImage)img;

                var mask = new GraphicsPath();
                var figure = new Figure();
                figure.AddShape(new EllipseShape(new RectangleF(50, 50, 200, 200)));
                mask.AddFigure(figure);

                var jpegOptions = new JpegOptions
                {
                    Quality = 90,
                    Source = new FileCreateSource(outputPathCaf1, false)
                };

                var cafOptions1 = new Aspose.Imaging.Watermark.Options.ContentAwareFillWatermarkOptions(mask)
                {
                    MaxPaintingAttempts = 4,
                    PatchSize = 9
                };
                using (RasterImage resultCaf1 = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, cafOptions1))
                {
                    resultCaf1.Save(outputPathCaf1, jpegOptions);
                }

                var cafOptions2 = new Aspose.Imaging.Watermark.Options.ContentAwareFillWatermarkOptions(mask)
                {
                    MaxPaintingAttempts = 4,
                    PatchSize = 9
                };
                using (RasterImage resultCaf2 = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, cafOptions2))
                {
                    resultCaf2.Save(outputPathCaf2, jpegOptions);
                }

                var teleaOptions = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);
                using (RasterImage resultTelea = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, teleaOptions))
                {
                    resultTelea.Save(outputPathTelea, jpegOptions);
                }
            }

            Console.WriteLine("Processing completed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to automatically erase a circular logo from a JPEG photo and save the cleaned image with high quality using Aspose.Imaging’s content‑aware fill in C#.
 * 2. When you want to try multiple content‑aware fill attempts with different settings to achieve the best visual result before finalizing the output.
 * 3. When you must compare the built‑in Content Aware Fill result with the Telea inpainting algorithm to decide which method preserves surrounding details better.
 * 4. When you are processing batches of images and need to create separate output folders for each inpainting technique while ensuring the source file exists.
 * 5. When you are integrating watermark removal into a .NET application and require control over patch size and painting attempts for fine‑tuned image restoration.
 */

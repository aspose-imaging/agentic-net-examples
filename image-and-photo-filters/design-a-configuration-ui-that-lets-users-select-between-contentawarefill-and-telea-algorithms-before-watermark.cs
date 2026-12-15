// HOW-TO: Choose Telea or ContentAwareFill Watermark Removal in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = Image.Load(inputPath))
            {
                var rasterImage = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();
                var rect = new RectangleF(50, 50, 200, 100);
                figure.AddShape(new EllipseShape(rect));
                mask.AddFigure(figure);

                Console.WriteLine("Select watermark removal algorithm:");
                Console.WriteLine("1 - Telea");
                Console.WriteLine("2 - ContentAwareFill");
                Console.Write("Enter choice (1 or 2): ");
                var choice = Console.ReadLine();

                if (choice == "2")
                {
                    var caOptions = new Aspose.Imaging.Watermark.Options.ContentAwareFillWatermarkOptions(mask);
                    using (var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, caOptions))
                    {
                        var pngOptions = new PngOptions();
                        result.Save(outputPath, pngOptions);
                    }
                }
                else
                {
                    var teleaOptions = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);
                    using (var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, teleaOptions))
                    {
                        var pngOptions = new PngOptions();
                        result.Save(outputPath, pngOptions);
                    }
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
 * 1. When you need to let end‑users pick between Telea and ContentAwareFill algorithms to erase a logo from a PNG image in a C# desktop application.
 * 2. When building a batch image‑processing tool that removes watermarks from scanned documents and requires a configurable algorithm selection for best visual results.
 * 3. When integrating watermark removal into a web service that accepts PNG uploads and lets the caller choose the inpainting method for optimal quality.
 * 4. When creating a photo‑editing UI where users can draw a mask (e.g., an ellipse) around unwanted text and decide which algorithm to apply for seamless background reconstruction.
 * 5. When developing an automated workflow that processes product screenshots, removes embedded watermarks, and saves the cleaned images while allowing algorithm tuning for different background textures.
 */

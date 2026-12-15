// HOW-TO: Batch Remove Watermarks from PNG Images Using Ellipse Mask and Telea in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Watermark;
using Aspose.Imaging.Watermark.Options;
using Aspose.Imaging.Shapes;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.png");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + "_clean.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (var image = Image.Load(inputPath))
                {
                    var rasterImage = (RasterImage)image;

                    var mask = new GraphicsPath();
                    var figure = new Figure();
                    float x = 50f;
                    float y = 50f;
                    float width = 200f;
                    float height = 200f;
                    figure.AddShape(new EllipseShape(new RectangleF(x, y, width, height)));
                    mask.AddFigure(figure);

                    var options = new TeleaWatermarkOptions(mask);

                    using (RasterImage result = WatermarkRemover.PaintOver(rasterImage, options))
                    {
                        var saveOptions = new PngOptions
                        {
                            ColorType = PngColorType.TruecolorWithAlpha
                        };
                        result.Save(outputPath, saveOptions);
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
 * 1. When you need to automatically clean a large set of PNG screenshots by removing circular watermarks before publishing them online.
 * 2. When you must preprocess scanned PNG receipts that contain a centered stamp, using an ellipse mask and the Telea inpainting algorithm to restore the background.
 * 3. When you want to prepare product PNG photos for an e‑commerce catalog by batch‑removing logo overlays that occupy a fixed elliptical area.
 * 4. When you are building a C# image‑analysis pipeline that requires PNG images without watermark artifacts for accurate computer‑vision results.
 * 5. When you need to sanitize PNG assets in a game’s resource folder by programmatically erasing circular copyright marks using Aspose.Imaging.
 */

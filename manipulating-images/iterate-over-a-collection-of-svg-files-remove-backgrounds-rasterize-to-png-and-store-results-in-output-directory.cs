// HOW-TO: Batch Remove Backgrounds from SVG and Convert to PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "input_svgs";
            string outputDir = "output_pngs";

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDir);

            var svgFiles = Directory.GetFiles(inputDir, "*.svg");

            foreach (var inputPath in svgFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    var vectorImage = image as VectorImage;
                    if (vectorImage != null)
                    {
                        vectorImage.RemoveBackground(new RemoveBackgroundSettings());
                    }

                    var pngOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        VectorRasterizationOptions = new VectorRasterizationOptions
                        {
                            BackgroundColor = Color.Transparent,
                            PageSize = image.Size
                        }
                    };

                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to automatically strip unwanted backgrounds from a large set of SVG icons before using them on a website.
 * 2. When you want to generate transparent PNG thumbnails from vector graphics for mobile app assets.
 * 3. When you have to preprocess SVG logos for printing by converting them to raster images with no background.
 * 4. When you are building a CI pipeline that converts designer‑provided SVG files into PNGs for a game’s UI.
 * 5. When you need to batch‑process SVG diagrams to create PNG versions that can be embedded in PDF reports.
 */

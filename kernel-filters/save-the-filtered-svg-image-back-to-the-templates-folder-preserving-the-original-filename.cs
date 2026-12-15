// HOW-TO: Convert SVG to PNG, Apply Sharpen Filter, and Overwrite Original File in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "templates/input.svg";
            string outputPath = "templates/input.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;

                using (var memoryStream = new MemoryStream())
                {
                    var pngOptions = new PngOptions();
                    svgImage.Save(memoryStream, pngOptions);
                    memoryStream.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(memoryStream))
                    {
                        double[,] customKernel = new double[,]
                        {
                            { 0, -1, 0 },
                            { -1, 5, -1 },
                            { 0, -1, 0 }
                        };

                        var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel);
                        raster.Filter(raster.Bounds, filterOptions);

                        var saveOptions = new PngOptions();
                        raster.Save(outputPath, saveOptions);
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
 * 1. When you need to programmatically convert an SVG template to a PNG, apply a sharpening convolution, and save the result using the same filename for downstream web rendering.
 * 2. When automating a batch process that updates vector graphics with raster filters before publishing them to a content management system.
 * 3. When generating high‑contrast thumbnails from SVG icons by rendering them to PNG and enhancing edges with a custom kernel in a C# application.
 * 4. When integrating image preprocessing into a reporting tool that replaces original SVG assets with filtered PNG versions to improve print quality.
 * 5. When building a server‑side service that receives SVG files, applies a sharpen filter, and stores the processed image back to the same location for consistency with existing file references.
 */

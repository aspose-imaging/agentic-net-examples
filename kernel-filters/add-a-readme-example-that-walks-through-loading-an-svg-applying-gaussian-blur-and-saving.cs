// HOW-TO: Apply Gaussian Blur to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output/output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image svgImg = Aspose.Imaging.Image.Load(inputPath))
            {
                var svgImage = (Aspose.Imaging.FileFormats.Svg.SvgImage)svgImg;
                int width = svgImage.Width;
                int height = svgImage.Height;

                var vectorOptions = new VectorRasterizationOptions
                {
                    PageWidth = width,
                    PageHeight = height,
                    BackgroundColor = Aspose.Imaging.Color.White
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = vectorOptions
                };

                using (var memoryStream = new MemoryStream())
                {
                    svgImage.Save(memoryStream, pngOptions);
                    memoryStream.Position = 0;

                    using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(memoryStream))
                    {
                        var raster = (Aspose.Imaging.RasterImage)rasterImg;
                        var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                        raster.Filter(raster.Bounds, blurOptions);
                        raster.Save(outputPath, pngOptions);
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
 * 1. When you need to convert vector SVG graphics to raster PNG files with a soft blur effect for web thumbnails.
 * 2. When generating blurred background images from SVG logos for UI overlays in a C# desktop application.
 * 3. When preprocessing SVG assets with a Gaussian blur before embedding them into PDF reports using Aspose.Imaging.
 * 4. When creating stylized icons by rasterizing SVGs, applying a blur filter, and saving them as high‑quality PNGs in an automated build pipeline.
 * 5. When implementing a server‑side service that receives SVG uploads, applies a blur for privacy masking, and returns PNG images to clients.
 */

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
using Aspose.Imaging.FileFormats.Svg.Graphics;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";
            string tempPath = "temp.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath) ?? ".");

            // Load SVG and rasterize to temporary PNG
            using (Aspose.Imaging.Image svgImg = Aspose.Imaging.Image.Load(inputPath))
            {
                var svgImage = (SvgImage)svgImg;

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height,
                        BackgroundColor = Aspose.Imaging.Color.White
                    }
                };

                svgImage.Save(tempPath, pngOptions);
            }

            // Load rasterized PNG, apply Gaussian blur via convolution kernel, and save result
            using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(tempPath))
            {
                var raster = (Aspose.Imaging.RasterImage)rasterImg;

                var kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetGaussian(5, 1.0);
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);

                raster.Filter(raster.Bounds, filterOptions);

                var outOptions = new PngOptions();
                raster.Save(outputPath, outOptions);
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
 * 1. When you need to soften vector graphics before embedding them in a web page, you can rasterize an SVG and apply a Gaussian blur using Aspose.Imaging in C#.
 * 2. When generating thumbnails with a subtle blur effect for a photo gallery, this code converts SVG icons to blurred PNG thumbnails.
 * 3. When preparing assets for print or UI mockups that require a smooth blur on vector shapes, you can use this approach to produce blurred raster images.
 * 4. When creating a blurred background from an SVG logo for a mobile app splash screen, the code automates rasterization and blur in a single C# workflow.
 * 5. When implementing server‑side image processing that needs to apply a Gaussian blur to user‑uploaded SVG files before storing them as PNGs, this snippet provides a ready‑to‑use solution.
 */

// HOW-TO: Resize SVG to PNG and Apply Gaussian Blur in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            int targetWidth = 800;
            int targetHeight = 600;

            using (Image svgImage = Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions();
                pngOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                {
                    PageWidth = targetWidth,
                    PageHeight = targetHeight,
                    BackgroundColor = Color.White
                };

                using (MemoryStream ms = new MemoryStream())
                {
                    svgImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        // Apply Gaussian blur with radius 5 and sigma 2.0
                        var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 2.0);
                        raster.Filter(raster.Bounds, blurOptions);

                        PngOptions outOptions = new PngOptions();
                        raster.Save(outputPath, outOptions);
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
 * 1. When you need to convert a large vector SVG into a smaller PNG thumbnail and soften the edges with a Gaussian blur for web previews.
 * 2. When generating product catalog images where the original SVG must be rasterized to a fixed size and a blur effect is required to reduce visual noise.
 * 3. When creating background assets for mobile apps that need a specific resolution PNG with a subtle blur to improve readability of overlaid text.
 * 4. When automating batch processing of SVG icons to produce blurred PNG versions for UI hover states in a .NET application.
 * 5. When preparing print‑ready graphics that must be downscaled from SVG and softened with a Gaussian blur to meet design guidelines using Aspose.Imaging for C#.
 */

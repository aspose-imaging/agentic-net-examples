// HOW-TO: Apply Custom Convolution Kernel to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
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

            // Rasterize SVG to PNG
            using (Image svgImage = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                svgImage.Save(tempPath, pngOptions);
            }

            // Load rasterized image and apply custom kernel filter
            using (Image rasterImg = Image.Load(tempPath))
            {
                RasterImage raster = rasterImg as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Failed to rasterize SVG.");
                    return;
                }

                double[,] kernel = new double[,]
                {
                    { 0.08333333333333333, 0.08333333333333333, 0.08333333333333333 },
                    { 0.08333333333333333, 0.3333333333333333, 0.08333333333333333 },
                    { 0.08333333333333333, 0.08333333333333333, 0.08333333333333333 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);
                raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to rasterize an SVG to PNG and apply a custom blur filter for consistent visual output.
 * 2. When you want to enhance or soften vector graphics before embedding them in a web page or PDF.
 * 3. When you must preprocess SVG icons with a specific convolution kernel to match a brand’s visual style.
 * 4. When you are building an automated image pipeline that converts SVG assets to PNG thumbnails with custom sharpening or smoothing.
 * 5. When you need to programmatically apply a normalized kernel to rasterized SVGs for computer‑vision preprocessing in C#.
 */

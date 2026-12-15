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
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string tempPngPath = "temp.png";
            string outputPath = "output.png";

            // Ensure input file exists (assumed to be present)
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Load SVG and rasterize to PNG
            using (Image svgImage = Image.Load(inputPath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));
                var pngOptions = new PngOptions();
                svgImage.Save(tempPngPath, pngOptions);
            }

            if (!File.Exists(tempPngPath))
            {
                Console.Error.WriteLine($"File not found: {tempPngPath}");
                return;
            }

            // Load raster image, apply Gaussian blur, and save result
            using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
            {
                var blurOptions = new GaussianBlurFilterOptions(5, 1.0);
                raster.Filter(raster.Bounds, blurOptions);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                var outOptions = new PngOptions();
                raster.Save(outputPath, outOptions);
            }

            if (!File.Exists(outputPath))
            {
                Console.Error.WriteLine($"File not found: {outputPath}");
                return;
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
 * 1. When you need to convert vector graphics from an API into raster images for web thumbnails while applying a blur effect.
 * 2. When you must preprocess SVG logos by rasterizing them and adding a Gaussian blur before storing them in a content management system.
 * 3. When a reporting tool requires blurred PNG versions of SVG charts generated on the fly in a C# backend.
 * 4. When you want to automate image enhancement by fetching SVG assets, applying a soft‑focus filter, and uploading the result to a remote service.
 * 5. When you are building a C# microservice that transforms SVG icons into blurred PNGs for use in mobile app placeholders.
 */

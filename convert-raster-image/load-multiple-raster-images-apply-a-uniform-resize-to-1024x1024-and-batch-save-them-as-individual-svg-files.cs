// HOW-TO: Batch Resize Multiple Raster Images To 1024x1024 And Save As SVG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace RasterToSvgBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input raster image paths
                string[] inputPaths = new string[]
                {
                    "input1.jpg",
                    "input2.png",
                    "input3.bmp"
                };

                // Hardcoded output directory
                string outputDirectory = "output";

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                foreach (string inputPath in inputPaths)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Load raster image
                    using (Image rasterImage = Image.Load(inputPath))
                    {
                        // Resize to 1024x1024
                        rasterImage.Resize(1024, 1024);

                        // Prepare output SVG path
                        string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".svg";
                        string outputPath = Path.Combine(outputDirectory, outputFileName);

                        // Ensure output directory exists (already created above, but follow rule)
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        // Save as SVG
                        var svgOptions = new SvgOptions();
                        rasterImage.Save(outputPath, svgOptions);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate scalable vector versions of a set of photos for responsive web design, you can batch resize them to a uniform size and save each as an SVG.
 * 2. When preparing product thumbnails for an e‑commerce catalog where all images must be 1024 × 1024 pixels and delivered as SVG for lossless scaling, this code automates the conversion.
 * 3. When migrating legacy raster assets to a vector‑friendly format for printing or UI icons, you can process multiple files at once, resizing them and exporting to SVG.
 * 4. When building an automated pipeline that ingests user‑uploaded JPEG, PNG, or BMP files, normalizes their dimensions, and stores them as SVG for downstream graphics processing, this snippet provides the core logic.
 * 5. When creating a batch job to convert a folder of mixed‑format images into uniformly sized SVG files for use in a mobile app that requires vector graphics, this approach handles loading, resizing, and saving automatically.
 */

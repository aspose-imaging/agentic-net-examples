// HOW-TO: Convert AVIF to PNG with Grain Reduction Using Gaussian Blur in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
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
            string inputPath = Path.Combine("Input", "sample.avif");
            string outputPath = Path.Combine("Output", "sample.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterCachedImage rci = (RasterCachedImage)image;
                if (!rci.IsCached)
                {
                    rci.CacheData();
                }

                var blurOptions = new GaussianBlurFilterOptions();
                blurOptions.Radius = 1;
                blurOptions.Sigma = 0.5;
                rci.Filter(rci.Bounds, blurOptions);

                using (PngOptions pngOptions = new PngOptions())
                {
                    rci.Save(outputPath, pngOptions);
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
 * 1. When you need to convert high‑efficiency AVIF photos to lossless PNGs for web delivery while removing grainy compression artifacts.
 * 2. When a desktop application must display AVIF images in a legacy viewer that only supports PNG, and you want to smooth the image before saving.
 * 3. When processing a batch of AVIF assets for print, you need to cache the raster data, apply a light Gaussian blur to reduce noise, and export to PNG for color‑accurate output.
 * 4. When integrating Aspose.Imaging into a C# service that receives user‑uploaded AVIF files and must store them as clean PNG thumbnails without visible grain.
 * 5. When creating an automated pipeline that converts AVIF screenshots to PNG for documentation, applying a subtle blur to ensure the final images look polished.
 */

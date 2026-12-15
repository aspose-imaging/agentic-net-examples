// HOW-TO: Apply Gaussian Blur to 8‑Bit PNG Converted from 16‑Bit in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\test16bit.png";
            string outputPath = "Output\\test8bit_filtered.png";
            string tempPath = "Output\\temp8bit.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

            // Convert 16-bit PNG to 8-bit PNG
            using (Image original = Image.Load(inputPath))
            {
                var opt8 = new PngOptions
                {
                    BitDepth = 8,
                    ColorType = PngColorType.Truecolor,
                    Source = new FileCreateSource(tempPath, false)
                };
                original.Save(tempPath, opt8);
            }

            // Apply Gaussian blur filter on the 8-bit image
            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                raster.Filter(raster.Bounds, filterOptions);

                var finalOpt = new PngOptions
                {
                    BitDepth = 8,
                    ColorType = PngColorType.Truecolor,
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, finalOpt);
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
 * 1. When you need to reduce a high‑depth PNG to 8‑bit before applying a blur for web‑optimized thumbnails.
 * 2. When testing how Aspose.Imaging’s filter engine handles color fidelity after down‑sampling 16‑bit images.
 * 3. When preparing medical or scientific PNG scans for fast visual inspection by converting and smoothing them in C#.
 * 4. When automating a batch process that converts 16‑bit PNG assets to 8‑bit and applies a Gaussian blur for game textures.
 * 5. When verifying that the GaussianBlurFilterOptions produce consistent results on images saved with different bit depths.
 */

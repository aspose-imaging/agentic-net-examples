// HOW-TO: Apply Motion Blur and Sharpen to PNG Drawing in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\drawing.png";
        string outputPath = "output\\result.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                // Motion blur (size 2, angle 0)
                var motionKernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(2, 0);
                var motionOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(motionKernel);
                raster.Filter(raster.Bounds, motionOptions);

                // Sharpen (3x3)
                var sharpenKernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Sharpen3x3;
                var sharpenOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(sharpenKernel);
                raster.Filter(raster.Bounds, sharpenOptions);

                var saveOptions = new PngOptions();
                raster.Save(outputPath, saveOptions);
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
 * 1. When you need to reduce noise in a scanned technical drawing before enhancing edges.
 * 2. When preparing a PNG illustration for printing and want a subtle motion blur followed by sharpening to improve visual clarity.
 * 3. When processing architectural blueprint images to smooth minor artifacts and then accentuate line details using C#.
 * 4. When creating thumbnails of hand‑drawn sketches where a light blur softens strokes before a sharpen filter restores crispness.
 * 5. When automating a batch workflow that loads raster drawings, applies a motion blur of size 2 and a 3×3 sharpen filter, and saves the result as PNG.
 */

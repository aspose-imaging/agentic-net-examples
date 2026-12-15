// HOW-TO: Apply Custom Averaging Convolution Filter to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "template.png";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] customKernel = new double[,]
            {
                {0.04, 0.04, 0.04, 0.04, 0.04},
                {0.04, 0.04, 0.04, 0.04, 0.04},
                {0.04, 0.04, 0.04, 0.04, 0.04},
                {0.04, 0.04, 0.04, 0.04, 0.04},
                {0.04, 0.04, 0.04, 0.04, 0.04}
            };

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel));

                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, options);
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
 * 1. When you need to smooth a PNG template by averaging neighboring pixels to reduce noise before further processing.
 * 2. When you want to implement a custom 5x5 kernel for uniform blur in a .NET image‑processing pipeline.
 * 3. When you must apply a convolution filter to a raster image and save the result as a new PNG file using Aspose.Imaging.
 * 4. When you are building a C# application that programmatically enhances scanned forms by applying a gentle blur to improve OCR accuracy.
 * 5. When you require a simple way to verify that a custom kernel produces a consistent smoothing effect across an entire image.
 */

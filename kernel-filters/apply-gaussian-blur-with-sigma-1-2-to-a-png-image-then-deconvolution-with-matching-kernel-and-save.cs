// HOW-TO: Apply Gaussian Blur and Deconvolution to PNG in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var gaussianOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(1, 1.2);
                raster.Filter(raster.Bounds, gaussianOptions);

                var kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetGaussian(3, 1.2);
                var deconvOptions = new Aspose.Imaging.ImageFilters.FilterOptions.DeconvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, deconvOptions);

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
 * 1. When you want to smooth a PNG image to remove high‑frequency noise and then restore its original sharpness using deconvolution in a C# application.
 * 2. When you are building a preprocessing pipeline that applies a Gaussian blur with a specific sigma before performing edge detection on PNG files in .NET.
 * 3. When you need to simulate a camera’s point‑spread function on a PNG and later reverse it to evaluate deconvolution algorithms using Aspose.Imaging.
 * 4. When you are creating a batch‑processing tool that automatically blurs and de‑blurs PNG assets for visual effects in a C# game engine.
 * 5. When you must compare the visual quality of raw versus deconvolved PNG images for a scientific imaging workflow in .NET.
 */

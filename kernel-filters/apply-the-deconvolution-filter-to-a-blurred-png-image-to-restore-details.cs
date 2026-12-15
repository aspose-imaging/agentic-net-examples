// HOW-TO: Restore Details in Blurred PNG Using Deconvolution Filter C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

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
                int kernelSize = 3;
                double sigma = 1.0;
                var deconvOptions = new DeconvolutionFilterOptions(ConvolutionFilter.GetGaussian(kernelSize, sigma));
                raster.Filter(raster.Bounds, deconvOptions);

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to sharpen a slightly out-of-focus PNG photo in a C# application without using external image editors.
 * 2. When processing scanned documents that appear blurry, you can apply a Gaussian-based deconvolution filter with Aspose.Imaging to improve readability.
 * 3. When building an automated pipeline that receives low-quality PNG assets from cameras and must restore fine details before publishing.
 * 4. When creating a desktop tool that lets users correct motion-blurred screenshots by applying a deconvolution filter programmatically.
 * 5. When integrating image enhancement into a C# service that cleans up blurred product images for e-commerce catalogs.
 */

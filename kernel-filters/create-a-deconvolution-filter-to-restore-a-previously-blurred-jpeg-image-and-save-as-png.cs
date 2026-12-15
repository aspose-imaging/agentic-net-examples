// HOW-TO: Restore Blurred JPEG Image With Deconvolution Filter To PNG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/blurred.jpg";
        string outputPath = "Output/restored.png";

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

                int size = 3;
                double sigma = 1.0;
                var gaussianKernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetGaussian(size, sigma);
                var deconvOptions = new Aspose.Imaging.ImageFilters.FilterOptions.DeconvolutionFilterOptions(gaussianKernel);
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
 * 1. When you receive a low‑quality JPEG photo that was blurred during capture and need to programmatically sharpen it before displaying it on a web page.
 * 2. When an automated batch process must clean up scanned documents saved as JPEGs and store the improved results as lossless PNG files for archival.
 * 3. When a photo‑editing application built with C# wants to apply a deconvolution filter using a Gaussian kernel to restore details in user‑uploaded images.
 * 4. When you need to convert a blurred JPEG to a PNG while preserving transparency and color fidelity after applying image restoration filters.
 * 5. When integrating Aspose.Imaging into a server‑side service that receives blurred JPEG uploads, restores them, and returns high‑quality PNGs to client applications.
 */

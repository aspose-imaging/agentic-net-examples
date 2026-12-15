// HOW-TO: Apply 5x5 Gaussian Blur with Sigma 1 Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel = ConvolutionFilter.GetGaussian(5, 1.0);
                image.Filter(image.Bounds, new ConvolutionFilterOptions(kernel));

                JpegOptions options = new JpegOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to soften a photo for a web gallery by applying a subtle Gaussian blur before saving it as a JPEG.
 * 2. When you want to reduce noise in scanned documents by using a 5×5 Gaussian kernel with sigma 1.0 and then export the cleaned image.
 * 3. When you are building a C# batch‑processing tool that automatically applies a consistent blur effect to multiple images for a marketing campaign.
 * 4. When you need to preprocess images for computer‑vision algorithms, smoothing them with a Gaussian filter to improve edge detection accuracy.
 * 5. When you are creating thumbnails that require a gentle blur to hide sensitive details while preserving overall image quality.
 */

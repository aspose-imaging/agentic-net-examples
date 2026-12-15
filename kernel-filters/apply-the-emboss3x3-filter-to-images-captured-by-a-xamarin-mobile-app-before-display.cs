// HOW-TO: Apply Emboss 3x3 Filter to JPEG and Save as PNG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.jpg";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                image.Filter(
                    image.Bounds,
                    new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                        Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3));

                image.Save(outputPath, new PngOptions());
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
 * 1. When a Xamarin mobile app must display user‑taken photos with a stylized emboss effect, you can load the JPEG, apply the Emboss3x3 convolution filter, and render the result as a PNG.
 * 2. When you need to preprocess images on the server side by converting high‑resolution JPEGs to PNGs with an emboss filter for consistent visual branding across platforms.
 * 3. When an e‑commerce site wants to showcase product images with a subtle 3‑D look, you can use Aspose.Imaging in C# to apply the Emboss3x3 filter before saving the images as PNG for web delivery.
 * 4. When a desktop utility processes batches of scanned documents, applying the Emboss3x3 filter can enhance edge contrast before archiving the files in lossless PNG format.
 * 5. When you are building a photo‑editing feature that caches image data for performance, the code demonstrates how to ensure the raster image is cached, apply a convolution filter, and save the transformed image efficiently.
 */

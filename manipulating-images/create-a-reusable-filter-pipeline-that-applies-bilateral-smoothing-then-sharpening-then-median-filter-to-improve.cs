// HOW-TO: Apply Bilateral Smoothing Sharpening and Median Filter Pipeline in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var bilateralOptions = new BilateralSmoothingFilterOptions();
                raster.Filter(raster.Bounds, bilateralOptions);

                var sharpenOptions = new SharpenFilterOptions();
                raster.Filter(raster.Bounds, sharpenOptions);

                var medianOptions = new MedianFilterOptions(3);
                raster.Filter(raster.Bounds, medianOptions);

                var jpegOptions = new JpegOptions();
                raster.Save(outputPath, jpegOptions);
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
 * 1. When you need to reduce noise in a JPEG photo while preserving edges before saving it for web display.
 * 2. When you want to enhance the sharpness of scanned documents after smoothing to improve OCR accuracy.
 * 3. When processing a batch of low‑light images to remove grain and then apply a median filter to eliminate remaining speckles.
 * 4. When preparing product images for an e‑commerce site, applying smoothing, sharpening, and median filtering to achieve a clean, high‑quality look.
 * 5. When building an image‑processing pipeline in a C# application that must sequentially apply bilateral smoothing, sharpening, and median filtering to improve overall visual quality.
 */

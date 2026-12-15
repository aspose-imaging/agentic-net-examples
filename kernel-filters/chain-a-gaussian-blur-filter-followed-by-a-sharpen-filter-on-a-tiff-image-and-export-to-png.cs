// HOW-TO: Apply Gaussian Blur Then Sharpen to TIFF and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());

                PngOptions pngOptions = new PngOptions();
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
 * 1. When you need to reduce noise in a high‑resolution TIFF scan before enhancing edges and delivering a web‑friendly PNG.
 * 2. When preparing scanned documents for OCR, applying a mild blur to smooth artifacts then sharpening to improve character clarity before converting to PNG.
 * 3. When creating thumbnails from large TIFF photos, you can blur to soften background details, sharpen the subject, and export a lightweight PNG.
 * 4. When processing medical imaging files that require noise reduction followed by edge enhancement, and the final format must be PNG for integration with other systems.
 * 5. When automating a batch workflow that cleans up TIFF images with a Gaussian blur, sharpens them, and stores the results as PNG files using Aspose.Imaging in a C# application.
 */

// HOW-TO: Apply Horizontal Motion Blur to TIFF and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.tif";
            string outputPath = "Output/result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] kernel = new double[,]
            {
                { 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0 },
                { 0.2, 0.2, 0.2, 0.2, 0.2 },
                { 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0 }
            };

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel));

                using (PngOptions pngOptions = new PngOptions())
                {
                    pngOptions.Source = new FileCreateSource(outputPath, false);
                    raster.Save(outputPath, pngOptions);
                }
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
 * 1. When you need to add a horizontal motion‑blur effect to scanned TIFF documents before converting them to web‑friendly PNG files.
 * 2. When you want to preprocess high‑resolution TIFF images for a slideshow by applying a custom convolution kernel and exporting the result as PNG.
 * 3. When an automated pipeline must transform archival TIFF photos with a motion blur filter to reduce file size and improve visual consistency in PNG format.
 * 4. When you are building a C# application that generates stylized thumbnails from TIFF sources by applying a horizontal blur and saving them as PNG images.
 * 5. When you need to programmatically apply a custom filter to medical TIFF scans and output the processed images as PNG for integration with a web viewer.
 */

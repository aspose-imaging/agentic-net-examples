// HOW-TO: Align Image DPI and Apply Median Filter in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output\\output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                double hDpi = image.HorizontalResolution;
                double vDpi = image.VerticalResolution;
                double alignedDpi = Math.Max(hDpi, vDpi);
                image.HorizontalResolution = alignedDpi;
                image.VerticalResolution = alignedDpi;

                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                JpegOptions saveOptions = new JpegOptions();
                image.Save(outputPath, saveOptions);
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
 * 1. When preparing photos for high‑resolution printing you need to equalize horizontal and vertical DPI before applying a median filter to remove noise.
 * 2. When normalizing scanned documents so that scaling is consistent across pages, you align the DPI and then denoise the image before saving as JPEG.
 * 3. When preprocessing images for OCR or computer‑vision pipelines, setting a uniform DPI ensures accurate size calculations and the median filter reduces speckle artifacts.
 * 4. When converting a batch of JPEGs for a web gallery and want consistent display dimensions, you first synchronize DPI values and apply a mild median filter to improve visual quality.
 * 5. When integrating Aspose.Imaging in a C# application that must correct uneven DPI metadata from camera files before further image processing, this code aligns the DPI and cleans the image.
 */

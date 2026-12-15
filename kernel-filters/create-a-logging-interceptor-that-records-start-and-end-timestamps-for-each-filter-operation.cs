// HOW-TO: Log Start and End Times for Image Filters in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                Console.WriteLine($"Median filter start: {DateTime.Now:O}");
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));
                Console.WriteLine($"Median filter end: {DateTime.Now:O}");

                Console.WriteLine($"Gaussian blur start: {DateTime.Now:O}");
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));
                Console.WriteLine($"Gaussian blur end: {DateTime.Now:O}");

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
 * 1. When you need to measure how long a median filter and Gaussian blur take while preprocessing JPEG photos in a C# batch job.
 * 2. When debugging image processing pipelines to verify that each filter is applied to the correct region of a raster image using Aspose.Imaging.
 * 3. When generating audit logs for regulatory compliance that require timestamps for every image transformation performed in a .NET application.
 * 4. When optimizing performance of a photo‑editing service by comparing filter execution times across different image sizes or filter parameters.
 * 5. When creating a console‑based utility that records the start and finish times of image filters to help developers troubleshoot slow rendering in C# projects.
 */

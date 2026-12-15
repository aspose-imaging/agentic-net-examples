// HOW-TO: Apply Bilateral Smoothing Followed by Sharpen Filter to PNG in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.png";
        string outputPath = "output\\output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var bilateralOptions = new Aspose.Imaging.ImageFilters.FilterOptions.BilateralSmoothingFilterOptions();
                raster.Filter(raster.Bounds, bilateralOptions);

                var sharpenOptions = new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions();
                raster.Filter(raster.Bounds, sharpenOptions);

                raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to clean up a noisy scanned PNG while preserving edge detail for a web‑ready image, you can apply bilateral smoothing then sharpening with Aspose.Imaging in C#.
 * 2. When preparing product photos for an e‑commerce catalog, you can reduce grain and enhance product outlines by chaining a bilateral filter and a sharpen filter on the raster image.
 * 3. When processing medical or scientific PNG scans that contain speckle noise, this code lets you smooth the image without blurring important structures and then sharpen the edges for better visual analysis.
 * 4. When automating a batch job that converts raw camera PNG files into clearer assets for a mobile app, you can use the combined filters to improve visual quality before saving.
 * 5. When integrating image preprocessing into a C# desktop application that requires both noise reduction and edge definition—such as a document‑scanning tool—you can use this Aspose.Imaging workflow to produce cleaner output files.
 */

// HOW-TO: Apply Gaussian Blur to JPEG and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.png";
        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
                outputDir = ".";
            Directory.CreateDirectory(outputDir);

            using (var image = Aspose.Imaging.Image.Load(inputPath))
            {
                var raster = (Aspose.Imaging.RasterImage)image;
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions());
                var pngOptions = new PngOptions();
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
 * 1. When preprocessing scanned JPEG documents to reduce noise before OCR, you can apply a Gaussian blur filter and convert them to PNG using Aspose.Imaging in C#.
 * 2. When preparing high‑resolution photographs for web delivery, you may need to blur the image slightly and change the format from JPEG to lossless PNG programmatically.
 * 3. When building a batch image‑processing pipeline that normalizes input files, applying a Gaussian blur filter ensures consistent smoothing before saving all images as PNG.
 * 4. When integrating document management software, you might blur confidential sections of a scanned image and store the result as a PNG to preserve quality.
 * 5. When creating a C# utility to clean up scanned forms, using Aspose.Imaging to blur and re‑encode the images helps improve downstream text extraction accuracy.
 */

// HOW-TO: Apply Gaussian Blur to JPEG While Preserving DPI Metadata in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\image.jpg";
        string outputPath = "output\\blurred.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image img = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)img;

                double originalHorizontalDpi = raster.HorizontalResolution;
                double originalVerticalDpi = raster.VerticalResolution;

                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0);
                raster.Filter(raster.Bounds, blurOptions);

                raster.HorizontalResolution = originalHorizontalDpi;
                raster.VerticalResolution = originalVerticalDpi;

                raster.Save(outputPath);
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
 * 1. When you need to soften a high‑resolution JPEG for a web gallery but must keep the original DPI for printing later.
 * 2. When generating blurred thumbnails from scanned documents while retaining the source image’s resolution metadata.
 * 3. When applying a Gaussian blur to medical imaging files in DICOM‑converted JPEGs without altering the diagnostic DPI information.
 * 4. When creating a privacy‑preserving background blur for user‑uploaded photos in a C# web app while ensuring the image’s DPI stays unchanged for downstream workflows.
 * 5. When processing batch images for a marketing campaign, applying a blur effect with Aspose.Imaging in .NET and maintaining the original DPI for consistent print layout.
 */

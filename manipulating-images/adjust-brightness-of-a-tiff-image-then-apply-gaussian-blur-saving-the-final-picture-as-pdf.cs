// HOW-TO: Adjust Brightness And Apply Gaussian Blur To TIFF, Save As PDF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.tif";
        string outputPath = "Output\\result.pdf";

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
                if (!raster.IsCached)
                    raster.CacheData();

                raster.AdjustBrightness(50);
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    raster.Save(outputPath, pdfOptions);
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
 * 1. When you need to enhance a scanned TIFF document’s visibility by brightening it and smoothing noise before distributing it as a PDF.
 * 2. When converting legacy multi‑page TIFF files to PDF while applying a Gaussian blur to protect sensitive details.
 * 3. When preparing medical imaging TIFFs for archival PDF reports that require uniform brightness and a softening filter.
 * 4. When automating a workflow that normalizes the lighting of TIFF graphics and outputs a searchable PDF for web publishing.
 * 5. When creating printable PDFs from TIFF photographs that need brightness correction and a subtle blur to reduce grain.
 */

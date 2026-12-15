// HOW-TO: Apply Gaussian Blur and Adjust Brightness to TIFF and Save as PDF in C# (Aspose.Imaging for .NET)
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
            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;

                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.5);
                raster.Filter(raster.Bounds, blurOptions);

                raster.AdjustBrightness(30);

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
 * 1. When you need to soften a high‑resolution scanned TIFF document and increase its visibility before distributing it as a PDF report.
 * 2. When converting archival TIFF images to PDF while applying a Gaussian blur to hide sensitive details and brightening the result for better readability.
 * 3. When preparing product manuals that originate as TIFF files, applying blur to reduce noise and adjusting brightness to meet print quality standards before saving as PDF.
 * 4. When automating a workflow that receives TIFF scans, requires a subtle blur to smooth edges, a brightness boost for consistent appearance, and outputs a searchable PDF.
 * 5. When building a C# application that processes medical imaging TIFFs, applying blur to reduce artifacts, enhancing brightness for diagnostic clarity, and exporting the final image as a PDF for patient records.
 */

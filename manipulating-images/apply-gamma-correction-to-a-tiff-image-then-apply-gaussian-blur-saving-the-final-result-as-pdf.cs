// HOW-TO: Apply Gamma Correction and Gaussian Blur to TIFF and Save as PDF in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = Path.Combine("Input", "input.tif");
            string outputPath = Path.Combine("Output", "output.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.AdjustGamma(2.2f);
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.5);
                raster.Filter(raster.Bounds, blurOptions);
                var pdfOptions = new PdfOptions();
                image.Save(outputPath, pdfOptions);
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
 * 1. When you need to enhance the brightness of a scanned TIFF document and then soften its details before distributing it as a PDF report.
 * 2. When a medical imaging application must apply gamma correction to improve contrast of a TIFF X‑ray image and add a blur filter to anonymize patient identifiers before exporting to PDF.
 * 3. When an archival system requires converting legacy TIFF photographs, adjusting their gamma for accurate colors, applying a subtle blur to reduce noise, and saving the result as a searchable PDF.
 * 4. When a web service generates PDF catalogs from high‑resolution TIFF product images, using gamma correction for consistent lighting and Gaussian blur for a smooth visual finish.
 * 5. When a document workflow automates the preparation of TIFF‑based forms, applying gamma correction and blur to meet printing standards and then bundling them into a single PDF file.
 */

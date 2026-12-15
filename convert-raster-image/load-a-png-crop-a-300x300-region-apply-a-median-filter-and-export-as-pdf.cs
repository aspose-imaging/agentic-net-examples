// HOW-TO: Crop PNG to 300x300, Apply Median Filter, Save as PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/input.png";
        string outputPath = "Output/output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Crop(new Rectangle(0, 0, 300, 300));

                MedianFilterOptions medianOptions = new MedianFilterOptions(3);
                image.Filter(image.Bounds, medianOptions);

                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    pdfOptions.Source = new FileCreateSource(outputPath, false);
                    image.Save(outputPath, pdfOptions);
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
 * 1. When you need to extract a specific 300 × 300 area from a large PNG, denoise it with a median filter, and deliver the result as a PDF report.
 * 2. When generating printable thumbnails from PNG assets that require edge smoothing before embedding them in PDF catalogs.
 * 3. When preprocessing scanned PNG images for archival by cropping to a region of interest, reducing noise, and converting to PDF for long‑term storage.
 * 4. When creating PDF invoices that include a cleaned‑up logo extracted from a PNG file with a fixed size and noise reduction.
 * 5. When building an automated workflow that converts user‑uploaded PNG screenshots into a cropped, filtered PDF page for documentation purposes.
 */

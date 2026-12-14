// HOW-TO: Resize PNG to 1200x800 Apply Median Filter and Save as PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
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
        string inputPath = "Input\\image.png";
        string outputPath = "Output\\processed.pdf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                {
                    image.CacheData();
                }

                image.Resize(1200, 800);
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                using (PdfOptions pdfOptions = new PdfOptions())
                {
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
 * 1. When you need to generate a PDF report from a high‑resolution PNG while reducing noise and enforcing a fixed 1200×800 layout.
 * 2. When a web service must accept user‑uploaded PNGs, apply a median filter to remove speckles, resize them, and return a PDF for printing.
 * 3. When an automated batch job processes product images, standardizes their dimensions, smooths artifacts, and archives them as PDF documents.
 * 4. When a desktop application creates printable invoices that include PNG logos, requiring the logos to be resized and denoised before embedding in a PDF.
 * 5. When a document conversion pipeline needs to transform scanned PNG pages into uniformly sized, filtered PDFs for OCR preprocessing.
 */

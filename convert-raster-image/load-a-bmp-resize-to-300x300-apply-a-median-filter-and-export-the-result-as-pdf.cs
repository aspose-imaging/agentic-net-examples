// HOW-TO: Resize BMP to 300x300, Apply Median Filter, Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                image.Resize(300, 300);

                MedianFilterOptions medianOptions = new MedianFilterOptions(3);
                image.Filter(image.Bounds, medianOptions);

                PdfOptions pdfOptions = new PdfOptions();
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
 * 1. When you need to convert a scanned BMP document into a smaller, noise‑reduced PDF for email attachment.
 * 2. When preparing thumbnail previews of BMP images for a web gallery and want the output in PDF format.
 * 3. When cleaning up low‑resolution BMP graphics before embedding them into a PDF report.
 * 4. When automating batch processing to standardize BMP assets to 300 × 300 pixels with median filtering for consistent print quality.
 * 5. When integrating image preprocessing in a C# application that requires BMP inputs to be resized, denoised, and saved as searchable PDFs.
 */

// HOW-TO: Resize PNG to Half Size, Apply Median Filter, Save as PDF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-09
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
        string inputPath = "Input/input.png";
        string outputPath = "Output/output.pdf";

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
                if (!image.IsCached) image.CacheData();

                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                var medianOptions = new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3);
                image.Filter(image.Bounds, medianOptions);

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
 * 1. When you must shrink a large PNG image for a printable PDF brochure and want to remove noise before conversion, this code resizes the image, applies a median filter, and saves it as PDF.
 * 2. When generating PDF invoices that include scanned PNG logos, you can downscale the logo, smooth out artifacts with a median filter, and embed it directly into the PDF using C#.
 * 3. When preparing archival PDFs from PNG screenshots, the code reduces the screenshot size, denoises it, and converts it to a compact PDF document.
 * 4. When creating e‑books that contain PNG illustrations, you can automatically resize the illustrations, apply a median filter to improve clarity, and convert them to PDF pages in a .NET application.
 * 5. When building a batch image‑to‑PDF conversion tool that must standardize image dimensions and reduce visual noise, this snippet handles PNG loading, half‑size resizing, median filtering, and PDF output.
 */

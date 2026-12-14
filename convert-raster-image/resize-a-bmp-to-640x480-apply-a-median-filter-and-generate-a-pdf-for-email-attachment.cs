// HOW-TO: Resize BMP to 640x480, Apply Median Filter and Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.bmp";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                raster.Resize(640, 480);
                var medianOptions = new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3);
                raster.Filter(raster.Bounds, medianOptions);
                raster.Save(outputPath, new PdfOptions());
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
 * 1. When you need to shrink a high‑resolution BMP scan to a standard 640×480 size, reduce noise with a median filter, and embed it in a PDF to email to clients.
 * 2. When generating automated reports that include scanned BMP images, you can resize and denoise them before converting to PDF for consistent attachment size.
 * 3. When building a C# service that processes user‑uploaded BMP photos, applying a median filter and converting to PDF ensures a clean, portable document for archival.
 * 4. When creating email‑ready PDFs from legacy BMP assets, resizing to 640×480 and filtering noise helps meet email size limits and improves readability.
 * 5. When integrating Aspose.Imaging into a workflow that converts BMP screenshots into compact PDF attachments, the code provides resizing, noise reduction, and format conversion in one step.
 */

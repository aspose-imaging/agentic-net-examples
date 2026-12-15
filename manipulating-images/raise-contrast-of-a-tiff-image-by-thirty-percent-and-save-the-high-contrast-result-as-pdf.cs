// HOW-TO: Increase TIFF Image Contrast By 30% And Save As PDF In C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input.tif";
        string outputPath = "Output/Result.pdf";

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
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }
                raster.AdjustContrast(0.3f);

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
 * 1. When you need to enhance the visual clarity of scanned TIFF documents before archiving them as searchable PDF files.
 * 2. When a medical imaging application must boost the contrast of DICOM‑derived TIFF scans by a specific percentage and output them as PDF reports.
 * 3. When an automated batch process has to convert legacy TIFF graphics to high‑contrast PDFs for faster web preview.
 * 4. When a printing workflow requires adjusting TIFF image contrast to meet print‑quality standards and then generate PDF proofs.
 * 5. When a document management system needs to programmatically improve TIFF image contrast and store the result in PDF format using C# and Aspose.Imaging.
 */

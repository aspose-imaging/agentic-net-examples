// HOW-TO: Create a Blurred 200x200 PNG Thumbnail and Save as PDF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.png";
            string outputPath = "Output\\thumbnail.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Filter(image.Bounds, new GaussianBlurFilterOptions(5, 1.5));
                image.Resize(200, 200);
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
 * 1. When you need to generate a small blurred preview of a PNG image for inclusion in a PDF catalog.
 * 2. When an e‑commerce site wants to display a soft‑focused 200×200 thumbnail of product photos inside PDF brochures.
 * 3. When a document‑generation workflow requires converting high‑resolution raster graphics into compact PDF thumbnails for quick preview.
 * 4. When you must apply a Gaussian blur filter to an image before resizing it to a fixed size for a thumbnail used in a reporting PDF.
 * 5. When automating batch processing of images to create consistent 200×200 PDF thumbnails for a digital asset management system.
 */

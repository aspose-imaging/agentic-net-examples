// HOW-TO: Create 200x200 BMP Thumbnail PDF With Median Filter In C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input/input.bmp";
        string outputPath = "Output/thumbnail.pdf";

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
                image.Filter(image.Bounds, new MedianFilterOptions(3));
                image.Resize(200, 200);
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
 * 1. When you need to generate a small PDF preview of a high‑resolution BMP for quick viewing in a document management system.
 * 2. When you want to reduce noise in a scanned BMP image before creating a thumbnail for a web gallery.
 * 3. When an application must convert legacy BMP assets into PDF thumbnails of a fixed size for consistent UI layout.
 * 4. When you are building a batch process that prepares printable PDF thumbnails from BMP files for email attachments.
 * 5. When you need to embed a filtered, resized BMP image into a PDF report without using external image editors.
 */

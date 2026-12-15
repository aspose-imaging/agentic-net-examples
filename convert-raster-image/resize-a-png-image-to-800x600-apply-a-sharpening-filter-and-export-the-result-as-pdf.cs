// HOW-TO: Resize PNG to 800x600, Sharpen, and Save as PDF in C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input\\image.png";
        string outputPath = "Output\\result.pdf";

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
                image.Resize(800, 600);
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());
                image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to generate a printable PDF from a high‑resolution PNG by scaling it to standard 800×600 dimensions and enhancing details with a sharpening filter.
 * 2. When an e‑commerce site must create thumbnail PDFs of product images for quick download, preserving image clarity after resizing.
 * 3. When a reporting tool requires converting uploaded PNG charts into uniformly sized PDF pages with improved sharpness for better readability.
 * 4. When automating batch processing of scanned PNG documents to produce compact PDF files with consistent dimensions and enhanced edge definition.
 * 5. When integrating Aspose.Imaging in a C# application to transform user‑provided PNG logos into 800×600 PDF assets with a sharpened appearance for branding materials.
 */

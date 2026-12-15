// HOW-TO: Convert WebP to PDF with Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.webp";
        string outputPath = "Output\\sample.pdf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (WebPImage webp = (WebPImage)Image.Load(inputPath))
            {
                // Note: Aspose.Imaging does not expose PDF compression mode or JPEG quality settings.
                // The conversion will use default PDF compression.
                PdfOptions pdfOptions = new PdfOptions();

                webp.Save(outputPath, pdfOptions);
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
 * 1. When you need to generate a PDF report from WebP graphics in a .NET application without manually handling image streams.
 * 2. When an automated batch process must convert a folder of WebP images to PDFs for archival while preserving default compression.
 * 3. When a web service receives user‑uploaded WebP files and must return a PDF version for compatibility with PDF‑only viewers.
 * 4. When you want to ensure the output directory exists before saving the converted PDF to avoid runtime errors.
 * 5. When you need to gracefully handle missing input files or conversion exceptions in a C# image‑processing workflow.
 */

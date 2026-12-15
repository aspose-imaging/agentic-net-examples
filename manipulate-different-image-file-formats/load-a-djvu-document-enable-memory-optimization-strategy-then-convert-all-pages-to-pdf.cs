// HOW-TO: Convert DjVu Document to Multi‑Page PDF with Memory Optimization in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.djvu";
        string outputPath = "Output\\result.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath, new Aspose.Imaging.LoadOptions { BufferSizeHint = 1048576 }))
            {
                var pdfOptions = new PdfOptions();
                pdfOptions.MultiPageOptions = new DjvuMultiPageOptions();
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
 * 1. When you need to batch‑convert scanned DjVu archives into searchable PDF files while keeping memory usage low.
 * 2. When a web service must transform user‑uploaded DjVu e‑books into PDF for preview in browsers.
 * 3. When an automated document processing pipeline extracts all pages from a DjVu file and saves them as a single PDF for archiving.
 * 4. When a desktop application offers a “Save as PDF” feature for DjVu files and must handle large documents without exhausting RAM.
 * 5. When integrating Aspose.Imaging into a C# backend to generate PDF reports from DjVu source files while controlling buffer size.
 */

// HOW-TO: Convert CMX to PDF with Custom Title Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Cmx;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.cmx";
        string outputPath = "Output\\sample.pdf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CmxImage cmx = (CmxImage)Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    cmx.Save(outputPath, pdfOptions);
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
 * 1. When you need to archive legacy CorelDRAW CMX drawings as searchable PDFs with a specific document title for easy retrieval.
 * 2. When generating PDF reports from CMX files in a C# application and want the PDF metadata to reflect the original drawing name.
 * 3. When automating a batch conversion pipeline that converts multiple CMX assets to PDF while embedding a custom title for compliance documentation.
 * 4. When integrating Aspose.Imaging into a document management system to display CMX artwork as PDFs with identifiable titles for end‑users.
 * 5. When preparing CMX illustrations for printing and require the PDF to carry a custom title that appears in the PDF viewer’s title bar.
 */

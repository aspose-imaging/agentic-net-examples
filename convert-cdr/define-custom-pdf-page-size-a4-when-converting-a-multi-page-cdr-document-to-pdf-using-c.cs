// HOW-TO: Convert Multi‑Page CDR to PDF with A4 Page Size in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.FileFormats.Cdr;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.cdr";
            string outputPath = "Output\\result.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    pdfOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = 595,
                        PageHeight = 842
                    };
                    pdfOptions.PageSize = new SizeF(595, 842);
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
 * 1. When a designer needs to batch‑export multi‑page CorelDRAW (CDR) files to printable A4 PDFs using C#.
 * 2. When an automated workflow must generate PDF reports from CDR assets while ensuring the output matches standard A4 dimensions.
 * 3. When a web service converts user‑uploaded CDR drawings to PDF for printing, requiring consistent page size across all pages.
 * 4. When a desktop application needs to preserve vector quality while rasterizing CDR pages into A4‑sized PDF documents.
 * 5. When a document management system archives CDR drawings as PDFs and must set the page size to A4 to comply with corporate printing standards.
 */

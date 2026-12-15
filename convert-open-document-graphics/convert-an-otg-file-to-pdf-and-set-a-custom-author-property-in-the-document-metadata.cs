// HOW-TO: Convert OTG to PDF and Set Author Metadata in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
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
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "Input", "sample.otg");
            string outputPath = Path.Combine(baseDir, "Output", "sample.pdf");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (PdfOptions pdfOptions = new PdfOptions())
            {
                pdfOptions.PdfDocumentInfo = new PdfDocumentInfo { Author = "Custom Author" };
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
 * 1. When you need to generate a searchable PDF from an OTG vector graphic while embedding the creator’s name for document tracking.
 * 2. When automating a batch process that converts design files (OTG) to PDF for client delivery and wants to include a custom author property for compliance.
 * 3. When integrating Aspose.Imaging into a C# application to export OTG schematics as PDFs with proper metadata for archiving in a document management system.
 * 4. When building a reporting tool that converts OTG charts to PDF and sets the author field so that the PDF viewer displays the correct contributor.
 * 5. When creating a workflow that transforms OTG files into PDFs for electronic signatures and needs to embed the signer’s name as the PDF author.
 */

// HOW-TO: Convert ODG to PDF with Custom Author and Title Metadata in C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "Input/sample.odg";
                string outputPath = "Output/sample.pdf";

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
                        pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();
                        pdfOptions.PdfDocumentInfo.Author = "Custom Author";
                        pdfOptions.PdfDocumentInfo.Title = "Custom Title";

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
}

/*
 * Real-World Use Cases:
 * 1. When a developer needs to generate PDF reports from OpenDocument graphics (ODG) and embed the creator’s name and document title for compliance tracking.
 * 2. When an application must batch‑convert user‑submitted ODG drawings into searchable PDFs while preserving custom metadata for a document management system.
 * 3. When a CAD or design tool exports ODG files and the downstream workflow requires PDFs with author and title fields populated for proper indexing.
 * 4. When a web service receives ODG files via upload and needs to return PDFs that include specific metadata for digital rights management.
 * 5. When automating archival of engineering diagrams, a developer can convert ODG to PDF and set metadata so that archive software can sort and retrieve files by author or title.
 */

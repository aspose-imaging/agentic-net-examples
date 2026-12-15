// HOW-TO: Convert ODG to PDF and Set Custom Author Metadata in C# (Aspose.Imaging for .NET)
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
                string inputPath = Path.Combine("Input", "sample.odg");
                string outputPath = Path.Combine("Output", "sample.pdf");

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
                        pdfOptions.PdfDocumentInfo = new PdfDocumentInfo
                        {
                            Author = "Custom Author"
                        };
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
 * 1. When you need to automate the conversion of OpenDocument Graphics (ODG) drawings to PDF files while embedding a specific author name for compliance reporting.
 * 2. When a document management system requires PDFs generated from ODG assets to include custom metadata so that the author can be searched later.
 * 3. When generating batch reports that combine design sketches (ODG) into PDFs and you must tag each file with the designer’s name for audit trails.
 * 4. When integrating Aspose.Imaging into a C# workflow that creates PDF portfolios from ODG files and needs to set the Author property for digital signatures.
 * 5. When building a web service that receives ODG uploads, converts them to PDF, and adds a custom author field to satisfy client branding guidelines.
 */

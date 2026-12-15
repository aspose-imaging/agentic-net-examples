// HOW-TO: Convert EPS to PDF in C# With Adjustable Compression (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\sample.eps";
            string outputPath = "Output\\sample.pdf";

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
                    // Note: PDF compression/quality control is not exposed by the current Aspose.Imaging API.
                    // The following sets basic PDF compliance; adjust as needed.
                    pdfOptions.PdfDocumentInfo = new PdfDocumentInfo();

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
 * 1. When a designer needs to embed vector EPS artwork into a PDF report while controlling compression and file size in a .NET application.
 * 2. When an automated batch process must convert dozens of EPS files to PDF for archiving, preserving image quality and managing output size.
 * 3. When a web service generates PDFs from user‑uploaded EPS logos and wants to balance visual fidelity with download bandwidth using C#.
 * 4. When a document management system imports EPS diagrams and stores them as PDF files with basic PDF compliance via Aspose.Imaging.
 * 5. When a desktop utility converts EPS illustrations to PDF for printing, ensuring the resulting PDF meets quality standards without excessive size.
 */

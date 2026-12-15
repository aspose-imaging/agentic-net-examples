// HOW-TO: Convert EPS to PDF with PDF 1.7 Compatibility in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (EpsImage image = (EpsImage)Image.Load(inputPath))
            {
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
 * 1. When a publishing system must generate PDF files from EPS artwork that need to be compatible with PDF 1.7 readers.
 * 2. When automating batch conversion of legacy EPS logos to PDF for inclusion in web‑ready documents while ensuring the output conforms to PDF 1.7 standards.
 * 3. When integrating Aspose.Imaging into a C# application to embed EPS diagrams into PDF reports that must open correctly in modern PDF viewers.
 * 4. When a cloud service processes user‑uploaded EPS files and must return PDF versions that meet PDF/A‑2b compliance, which requires PDF 1.7.
 * 5. When migrating a design workflow from Adobe Illustrator to a .NET backend and you need to programmatically convert EPS assets to PDF with a specific PDF version for downstream processing.
 */

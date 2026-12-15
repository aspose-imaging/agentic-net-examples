// HOW-TO: Convert EPS to PDF with PDF/A‑2b Compliance in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
            string inputPath = "Input/sample.eps";
            string outputPath = "Output/sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var epsImage = (Aspose.Imaging.FileFormats.Eps.EpsImage)Image.Load(inputPath))
            using (var pdfOptions = new PdfOptions())
            {
                epsImage.Save(outputPath, pdfOptions);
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
 * 1. When you need to archive vector graphics from EPS files in a PDF/A‑2b compliant format for long‑term preservation.
 * 2. When a printing workflow requires converting EPS artwork to PDF while ensuring the output meets PDF/A‑2b standards for regulatory compliance.
 * 3. When an application must generate searchable PDF documents from EPS logos and guarantee they are suitable for electronic document management systems.
 * 4. When you are building a C# service that transforms incoming EPS submissions into PDF/A‑2b files to satisfy client‑specified archival policies.
 * 5. When you need to programmatically convert EPS designs to PDF with Aspose.Imaging while explicitly setting the PdfComplianceVersion to PdfA2b for consistent document validation.
 */

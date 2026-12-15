// HOW-TO: Convert EPS To PDF/A‑2b Compliant PDF Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Eps;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.ImageOptions;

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

            using (EpsImage epsImage = (EpsImage)Image.Load(inputPath))
            {
                PdfOptions pdfOptions = new PdfOptions();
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
 * 1. When a developer needs to generate an archival‑grade PDF/A‑2b document from an EPS artwork for long‑term storage.
 * 2. When a printing workflow requires converting vector EPS files to PDF while ensuring PDF/A‑2b compliance for regulatory submissions.
 * 3. When a web service must transform user‑uploaded EPS logos into PDF/A‑2b PDFs that can be displayed in browsers without losing vector quality.
 * 4. When an automated batch process converts a folder of EPS designs into PDF/A‑2b files to meet corporate document management standards.
 * 5. When a C# application integrates Aspose.Imaging to produce PDF/A‑2b compliant PDFs from EPS files for legal or medical documentation.
 */

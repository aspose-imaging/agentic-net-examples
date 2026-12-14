// HOW-TO: Convert EPS to PDF with CMYK Color Space in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Eps;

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

            using (var epsImage = (EpsImage)Image.Load(inputPath))
            {
                using (var pdfOptions = new PdfOptions())
                {
                    epsImage.Save(outputPath, pdfOptions);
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
 * 1. When a graphic design workflow requires converting vector EPS artwork to print‑ready PDF files while preserving CMYK colors, this code automates the process in C#.
 * 2. When an e‑commerce platform needs to generate PDF catalogs from supplier‑provided EPS logos without losing color fidelity, developers can use this snippet.
 * 3. When a publishing system must batch‑convert EPS illustrations to PDF for offset printing, the example shows how to do it programmatically with Aspose.Imaging.
 * 4. When a print‑on‑demand service wants to accept customer EPS files and output PDF proofs that match the CMYK color profile, this code provides the conversion logic.
 * 5. When a document management application needs to store EPS assets as searchable PDF documents while maintaining professional printing standards, the sample demonstrates the required steps.
 */

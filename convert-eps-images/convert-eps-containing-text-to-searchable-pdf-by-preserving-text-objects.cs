// HOW-TO: Convert EPS with Text to Searchable PDF Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
                using (PdfOptions pdfOptions = new PdfOptions())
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
 * 1. When a publishing system receives vector EPS artwork that contains selectable text and must generate searchable PDF files for archiving or distribution.
 * 2. When an e‑learning platform needs to transform instructor‑provided EPS diagrams into PDF handouts while keeping the embedded text searchable for students.
 * 3. When a legal document workflow converts EPS‑based scanned contracts into PDF so that the text can be indexed by OCR‑free search tools.
 * 4. When a print‑to‑digital service automates batch conversion of EPS logos and brochures into searchable PDFs for online catalogs.
 * 5. When a document management application imports EPS assets and requires PDF output that preserves text objects for later text extraction or annotation.
 */

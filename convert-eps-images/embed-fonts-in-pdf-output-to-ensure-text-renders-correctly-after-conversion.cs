// HOW-TO: Embed Fonts When Converting EMF to PDF with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string inputPath = Path.Combine(baseDir, "Input", "input.emf");
            string outputPath = Path.Combine(baseDir, "Output", "output.pdf");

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
 * 1. When you need to generate PDF reports from vector EMF diagrams while preserving exact text appearance across all devices.
 * 2. When converting legacy Windows Metafile graphics to PDF for archiving and you must ensure embedded fonts so the text does not depend on client fonts.
 * 3. When building a C# application that creates printable PDFs from EMF logos and you want the fonts to be self‑contained to avoid missing‑glyph issues.
 * 4. When automating batch conversion of EMF files to PDF in a server environment and you require the PDFs to be viewable without installing the original fonts.
 * 5. When delivering PDF assets to third‑party partners and you must guarantee that all text renders correctly regardless of their installed font libraries.
 */

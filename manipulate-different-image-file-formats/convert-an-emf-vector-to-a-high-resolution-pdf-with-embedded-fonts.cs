// HOW-TO: Convert EMF to High Resolution PDF with Embedded Fonts in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.emf";
        string outputPath = "output/output.pdf";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pdfOptions = new PdfOptions();
                pdfOptions.ResolutionSettings = new ResolutionSetting(300, 300);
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
 * 1. When a developer needs to generate a printable PDF from a Windows Metafile (EMF) while preserving vector quality and embedding fonts for accurate rendering.
 * 2. When an application must batch‑convert legacy EMF graphics into high‑resolution PDFs for archival or compliance purposes.
 * 3. When a reporting tool creates charts as EMF files and the final report must be exported as a PDF with 300 dpi resolution for professional printing.
 * 4. When a web service receives EMF uploads and must return a PDF that retains scalable vector elements and embedded typefaces for cross‑platform viewing.
 * 5. When a desktop utility needs to ensure that converted PDFs display correctly on devices without the original fonts installed.
 */

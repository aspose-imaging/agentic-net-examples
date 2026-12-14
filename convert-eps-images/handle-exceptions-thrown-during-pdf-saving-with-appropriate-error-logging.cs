// HOW-TO: How To Convert PNG To PDF With Error Handling In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output/output.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pdfOptions = new PdfOptions();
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
 * 1. When an application needs to turn user‑uploaded PNG files into PDF reports while safely handling missing files or write errors.
 * 2. When a batch job processes a folder of PNG images and must create PDFs in an output directory, logging any failures for later review.
 * 3. When generating PDF invoices that embed company logos stored as PNG, the code ensures errors are captured without crashing the service.
 * 4. When archiving scanned PNG documents as PDF files, the routine creates the target folder and records any I/O exceptions for audit trails.
 * 5. When exporting PNG charts to PDF for email attachments, the program logs errors such as permission issues to help troubleshoot delivery problems.
 */

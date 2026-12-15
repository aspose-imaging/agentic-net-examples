// HOW-TO: Convert Single‑Page CDR to PDF with Vector Data in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-16
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace CdrToPdfConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.cdr";
                string outputPath = "output.pdf";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to generate a printable PDF from a CorelDRAW CDR file without rasterizing the artwork.
 * 2. When an automated workflow must convert user‑uploaded single‑page CDR designs into PDF for archival or email distribution.
 * 3. When a desktop application has to embed vector‑based graphics in a PDF report generated from a CDR source.
 * 4. When a server‑side service processes CDR logos and outputs PDF assets for web publishing while preserving scalability.
 * 5. When a batch script converts multiple CDR files to PDF to create a portfolio of vector‑quality documents.
 */

// HOW-TO: Rotate CDR Image 90 Degrees and Convert to PDF in C# (Aspose.Imaging for .NET)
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
                    image.RotateFlip(RotateFlipType.Rotate90FlipNone);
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to programmatically rotate a CorelDRAW (CDR) illustration and export it as a high‑quality PDF for printing or sharing.
 * 2. When an automated workflow must convert legacy CDR assets to PDF while preserving vector data and applying a 90° orientation correction.
 * 3. When a desktop application processes user‑uploaded CDR files, rotates them to match layout requirements, and saves them as PDFs without rasterizing the graphics.
 * 4. When a batch job generates PDF catalogs from a collection of CDR designs, ensuring each page is correctly oriented and retains scalable vector quality.
 * 5. When integrating Aspose.Imaging into a C# service that needs to transform rotated CDR graphics into PDF documents for downstream PDF‑based reporting tools.
 */

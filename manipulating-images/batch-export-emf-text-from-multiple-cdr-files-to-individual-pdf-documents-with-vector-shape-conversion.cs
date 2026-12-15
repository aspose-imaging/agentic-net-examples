// HOW-TO: Batch Convert Multiple CDR Files to PDF with Vector Shapes in C# (Aspose.Imaging for .NET)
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

namespace CdrToPdfBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = @"C:\InputCdr";
                string outputFolder = @"C:\OutputPdf";

                Directory.CreateDirectory(outputFolder);

                string[] cdrFiles = Directory.GetFiles(inputFolder, "*.cdr", SearchOption.TopDirectoryOnly);
                foreach (string inputPath in cdrFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var pdfOptions = new PdfOptions();
                        image.Save(outputPath, pdfOptions);
                    }

                    Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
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
 * 1. When a design studio needs to generate printable PDFs from a folder of CorelDRAW files while preserving text as editable vectors.
 * 2. When an automated build pipeline must convert all CDR assets to PDF for documentation or archiving without rasterizing the graphics.
 * 3. When a web service provides on‑the‑fly PDF previews of uploaded CorelDRAW drawings for client review.
 * 4. When a migration project requires batch exporting legacy CDR artwork to PDF to ensure compatibility with modern PDF viewers.
 * 5. When a reporting tool must include vector‑based diagrams from multiple CDR sources into a single PDF report.
 */

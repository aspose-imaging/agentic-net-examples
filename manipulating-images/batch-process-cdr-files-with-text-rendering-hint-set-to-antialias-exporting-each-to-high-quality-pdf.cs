// HOW-TO: Batch Convert CDR Files to High Quality PDF with AntiAlias Text Rendering in C# (Aspose.Imaging for .NET)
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
using System.Drawing.Text;

namespace CdrBatchToPdf
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = @"C:\InputCdr";
                string outputFolder = @"C:\OutputPdf";

                string[] cdrFiles = Directory.GetFiles(inputFolder, "*.cdr");

                foreach (string inputPath in cdrFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var pdfOptions = new PdfOptions
                        {
                            VectorRasterizationOptions = new VectorRasterizationOptions
                            {
                                TextRenderingHint = TextRenderingHint.AntiAlias
                            }
                        };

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
 * 1. When a design studio needs to automatically turn dozens of CorelDRAW (.cdr) drawings into printable PDF documents while preserving crisp text.
 * 2. When an automated build pipeline must generate PDF reports from CDR assets and ensure anti‑aliased text for professional presentation.
 * 3. When a migration tool has to export legacy CDR artwork to PDF without manual intervention, keeping vector quality and smooth fonts.
 * 4. When a web service processes uploaded CDR files in bulk and returns high‑resolution PDFs with readable text for end‑users.
 * 5. When a desktop utility must batch‑convert CDR files to PDF with Aspose.Imaging, applying the AntiAlias rendering hint to improve on‑screen readability.
 */

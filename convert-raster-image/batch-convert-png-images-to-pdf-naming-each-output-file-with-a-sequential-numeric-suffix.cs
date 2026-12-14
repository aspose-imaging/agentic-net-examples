// HOW-TO: Batch Convert Multiple PNG Files to Sequentially Named PDFs in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace PngToPdfBatch
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputDirectory = @"C:\InputPngs";
                string outputDirectory = @"C:\OutputPdfs";

                string[] pngFiles = Directory.GetFiles(inputDirectory, "*.png");
                int counter = 1;
                foreach (string inputPath in pngFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputFileName = $"output_{counter}.pdf";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        var pdfOptions = new PdfOptions();
                        image.Save(outputPath, pdfOptions);
                    }

                    counter++;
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
 * 1. When you need to archive a folder of scanned PNG receipts as individual PDF documents with numbered filenames.
 * 2. When an automated report generator must turn each chart saved as PNG into a separate PDF for easy distribution.
 * 3. When a web service processes user‑uploaded PNG images and stores them as PDF files with a predictable numeric sequence.
 * 4. When a desktop utility has to batch‑convert product‑image PNGs into PDFs for printing, ensuring each file is uniquely numbered.
 * 5. When a migration script moves legacy PNG assets into a PDF‑based document management system while preserving order through sequential naming.
 */

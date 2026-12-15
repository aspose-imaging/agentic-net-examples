// HOW-TO: Batch Convert WebP Images to PDF in C# with Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

namespace WebPToPdfBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output folders
                string inputFolder = @"C:\WebPInput";
                string outputFolder = @"C:\PdfOutput";

                // Get all WebP files in the input folder
                string[] webpFiles = Directory.GetFiles(inputFolder, "*.webp", SearchOption.TopDirectoryOnly);

                foreach (string inputPath in webpFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Determine output PDF path
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".pdf";
                    string outputPath = Path.Combine(outputFolder, outputFileName);

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load WebP image
                    using (Image image = Image.Load(inputPath))
                    {
                        // Save as PDF
                        PdfOptions pdfOptions = new PdfOptions();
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
 * 1. When you need to generate printable PDF reports from a collection of WebP graphics stored on a server.
 * 2. When an e‑commerce platform must convert product photos saved as WebP into PDF catalogs for offline distribution.
 * 3. When a document management system has to archive WebP assets as PDF files while preserving the original filenames.
 * 4. When a batch processing job must automatically transform all WebP files in a folder into PDFs for compliance filing.
 * 5. When a Windows desktop application requires a simple C# routine to convert user‑selected WebP images to PDFs in a specified output directory.
 */

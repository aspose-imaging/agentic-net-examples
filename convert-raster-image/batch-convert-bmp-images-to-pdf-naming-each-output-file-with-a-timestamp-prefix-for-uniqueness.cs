// HOW-TO: Batch Convert BMP Images to PDF with Timestamped Filenames in C# (Aspose.Imaging for .NET)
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

namespace BatchBmpToPdf
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\Images\Input";
                string outputDirectory = @"C:\Images\Output";

                // Get all BMP files in the input directory
                string[] bmpFiles = Directory.GetFiles(inputDirectory, "*.bmp");

                foreach (string bmpPath in bmpFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(bmpPath))
                    {
                        Console.Error.WriteLine($"File not found: {bmpPath}");
                        continue;
                    }

                    // Create a timestamp prefix
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    string outputFileName = $"{timestamp}_{Path.GetFileNameWithoutExtension(bmpPath)}.pdf";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load BMP image and save as PDF
                    using (Image image = Image.Load(bmpPath))
                    {
                        var pdfOptions = new PdfOptions();
                        image.Save(outputPath, pdfOptions);
                    }

                    Console.WriteLine($"Converted: {bmpPath} -> {outputPath}");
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
 * 1. When you need to archive a large collection of legacy BMP screenshots as searchable PDF documents while ensuring each file has a unique timestamped name.
 * 2. When an automated nightly job must transform newly uploaded BMP assets into PDF reports for compliance and the timestamp prevents overwriting.
 * 3. When a document management system requires converting scanned BMP files to PDF and uses a timestamp prefix to maintain chronological order.
 * 4. When a web service processes user‑submitted BMP drawings and stores them as PDF files with unique names to avoid naming collisions.
 * 5. When migrating a legacy image repository to PDF format and you need a simple C# script that batches the conversion and timestamps each output for version tracking.
 */

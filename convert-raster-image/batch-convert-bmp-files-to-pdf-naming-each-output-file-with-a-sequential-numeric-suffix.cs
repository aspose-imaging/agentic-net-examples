// HOW-TO: Batch Convert BMP Images to PDF with Sequential Filenames in C# (Aspose.Imaging for .NET)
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
                string inputDirectory = @"C:\InputBmp";
                string outputDirectory = @"C:\OutputPdf";

                // Get all BMP files in the input directory
                string[] bmpFiles = Directory.GetFiles(inputDirectory, "*.bmp");

                int counter = 1;
                foreach (string inputPath in bmpFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Construct output file path with sequential numeric suffix
                    string outputFileName = $"output_{counter}.pdf";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);
                    counter++;

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load BMP image and save as PDF
                    using (Image image = Image.Load(inputPath))
                    {
                        var pdfOptions = new PdfOptions();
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to archive a collection of legacy BMP screenshots as PDF documents with automatically numbered filenames.
 * 2. When a reporting system must generate PDF pages from multiple BMP charts and store them in a predictable sequence for downstream processing.
 * 3. When a migration script converts user‑uploaded BMP assets into PDF format while ensuring each file receives a unique incremental name.
 * 4. When an automated build pipeline creates PDF manuals from BMP diagrams, placing the results in a dedicated output folder.
 * 5. When a desktop utility processes a folder of scanned BMP images and saves them as PDF files named output_1.pdf, output_2.pdf, etc., for easy reference.
 */

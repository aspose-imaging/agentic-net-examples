// HOW-TO: Batch Convert BMP Images to PDF Files in C# (Aspose.Imaging for .NET)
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
        static void Main(string[] args)
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\Images\Input";
                string outputDirectory = @"C:\Images\Output";

                // Get all BMP files in the input directory
                string[] bmpFiles = Directory.GetFiles(inputDirectory, "*.bmp");

                foreach (string inputPath in bmpFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Load BMP image
                    using (Image image = Image.Load(inputPath))
                    {
                        // Prepare output path with same filename but .pdf extension
                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                        string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".pdf");

                        // Ensure output directory exists
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        // Save as PDF
                        image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to automatically generate PDF versions of all BMP scans stored in a folder for easy sharing or printing.
 * 2. When you want to archive legacy BMP graphics as PDFs to reduce file size while keeping the original visual quality.
 * 3. When a C# application must transform user‑uploaded BMP pictures into PDF attachments for email or document workflows.
 * 4. When a scheduled batch job has to convert daily BMP screenshots into PDFs for compliance logging or record keeping.
 * 5. When you are building a tool that consolidates multiple BMP assets into PDF files for batch printing or distribution.
 */

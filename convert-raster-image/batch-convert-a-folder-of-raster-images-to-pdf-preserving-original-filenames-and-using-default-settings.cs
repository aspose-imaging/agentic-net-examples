// HOW-TO: Batch Convert Raster Images to PDF with Original Filenames in C# (Aspose.Imaging for .NET)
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

namespace RasterToPdfBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputFolder = @"C:\Images\Input";
                string outputFolder = @"C:\Images\Output";

                // Ensure output base directory exists
                Directory.CreateDirectory(outputFolder);

                // Define supported raster image extensions
                string[] extensions = new[] { ".png", ".jpg", ".jpeg", ".tif", ".tiff", ".gif", ".bmp" };

                // Get all files with supported extensions
                var files = Directory.GetFiles(inputFolder);
                foreach (var inputPath in files)
                {
                    // Check if file has a supported extension
                    if (Array.IndexOf(extensions, Path.GetExtension(inputPath).ToLowerInvariant()) < 0)
                        continue;

                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Prepare output PDF path preserving original filename
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load the raster image and save as PDF using default settings
                    using (Image image = Image.Load(inputPath))
                    {
                        image.Save(outputPath, new PdfOptions());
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
 * 1. When you need to generate PDF documents from a large collection of PNG, JPEG, or TIFF files in a single step while keeping each file’s original name.
 * 2. When an automated nightly job must archive scanned images as PDFs without manually specifying conversion options.
 * 3. When a web service receives uploaded raster pictures and must store them as PDFs for downstream processing or compliance.
 * 4. When a desktop utility has to transform user‑selected image folders into PDF portfolios for easy sharing or printing.
 * 5. When a migration script moves legacy bitmap assets into PDF format to reduce storage size while preserving the existing naming convention.
 */

// HOW-TO: Convert TIFF to PDF with Multiple Font Folders in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.tif";
            string outputPath = "Output/sample.pdf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            string[] fontDirs = new string[] { "Fonts/Dir1", "Fonts/Dir2" };
            FontSettings.SetFontsFolders(fontDirs, true);

            using (Image tiffImage = Image.Load(inputPath))
            {
                using (PdfOptions pdfOptions = new PdfOptions())
                {
                    tiffImage.Save(outputPath, pdfOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When an application must convert scanned TIFF documents containing Asian or Arabic text to searchable PDFs, and the required fonts are stored in several custom directories.
 * 2. When a batch processing service needs to generate PDFs from TIFF images while ensuring that embedded fonts for different scripts are loaded from multiple folder locations.
 * 3. When a document management system supports user‑uploaded TIFF files with special characters and must embed the correct fonts by configuring FontSettings with several font paths.
 * 4. When a reporting tool creates PDF reports from TIFF charts and diagrams that use custom corporate fonts located in separate directories.
 * 5. When a multilingual e‑learning platform converts TIFF lecture slides to PDF and must include fonts for Cyrillic, Hindi, and other scripts stored across multiple font folders.
 */

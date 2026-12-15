// HOW-TO: How To Convert DjVu To TIFF And Get Page Dimensions In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/sample.djvu";
            string outputPath = "output/converted.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int pageIndex = 0;
                foreach (var page in djvu.Pages)
                {
                    Console.WriteLine($"Page {pageIndex}: Width={page.Width}, Height={page.Height}");
                    pageIndex++;
                }

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffDeflateBw);
                djvu.Save(outputPath, tiffOptions);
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
 * 1. When you need to batch‑process DjVu documents and extract each page’s width and height before converting them to compressed TIFF files for archival.
 * 2. When an application must display DjVu page size information to users and then store the pages as lossless TIFF for further editing.
 * 3. When integrating a document workflow that requires converting multi‑page DjVu scans into TIFF format while preserving page dimensions for downstream OCR processing.
 * 4. When automating the migration of legacy DjVu manuals to TIFF images and need to verify page dimensions to ensure layout consistency.
 * 5. When building a C# service that reads DjVu files, logs each page’s resolution, and outputs a compressed black‑and‑white TIFF for printing or storage.
 */

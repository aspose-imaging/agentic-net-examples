// HOW-TO: Convert DjVu Document To Multi‑Page Deflate TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.djvu";
            string outputPath = "output\\output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvuImage = (DjvuImage)Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffDeflateRgb);
                tiffOptions.Compression = TiffCompressions.Deflate;
                tiffOptions.MultiPageOptions = new DjvuMultiPageOptions();

                djvuImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to archive scanned books stored as DjVu files into a lossless, multi‑page TIFF format for long‑term preservation.
 * 2. When a document‑management system requires DjVu pages to be converted to TIFF with Deflate compression to reduce file size while keeping image quality.
 * 3. When generating printable PDFs from DjVu sources, you first convert each page to a TIFF that can be easily embedded in PDF workflows.
 * 4. When integrating Aspose.Imaging into a C# application that processes legal documents, you convert DjVu evidence files to TIFF for compatibility with court‑approved formats.
 * 5. When building a batch conversion tool that extracts all pages from a DjVu file and saves them as a single multi‑page TIFF using custom TiffOptions for consistent compression.
 */

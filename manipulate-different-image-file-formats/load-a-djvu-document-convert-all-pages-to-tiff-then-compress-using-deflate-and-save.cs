// HOW-TO: Convert Multi-Page DjVu To Deflate-Compressed TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "input.djvu");
            string outputPath = Path.Combine("Output", "output.tif");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                using (TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffDeflateRgb))
                {
                    tiffOptions.MultiPageOptions = new DjvuMultiPageOptions();
                    djvu.Save(outputPath, tiffOptions);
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
 * 1. When you need to archive scanned books stored as DjVu by converting each page into a single Deflate‑compressed TIFF file for long‑term storage.
 * 2. When a document workflow requires converting multi‑page DjVu manuals into TIFF images to be processed by OCR engines that only accept TIFF input.
 * 3. When you must reduce the file size of DjVu diagrams before sending them to a client that only supports TIFF with lossless compression.
 * 4. When integrating a .NET application that extracts each page of a DjVu presentation and saves it as a high‑quality, compressed TIFF for printing pipelines.
 * 5. When building a batch conversion tool that automatically transforms a folder of DjVu files into multi‑page TIFFs with Deflate compression for compliance with archival standards.
 */

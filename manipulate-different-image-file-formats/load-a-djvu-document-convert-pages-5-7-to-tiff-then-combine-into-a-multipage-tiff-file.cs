// HOW-TO: Convert DjVu Pages 5 to 7 into a Multipage TIFF in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                tiffOptions.MultiPageOptions = new DjvuMultiPageOptions(new IntRange(5, 7));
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
 * 1. When you need to extract a specific range of pages from a DjVu document and archive them as a single multipage TIFF for easier viewing or printing.
 * 2. When an application must convert scanned book sections stored in DjVu format into LZW‑compressed TIFF files to reduce file size while preserving image quality.
 * 3. When a workflow requires merging selected DjVu pages (e.g., pages 5‑7) into one TIFF file to embed in a PDF or email attachment.
 * 4. When automating document processing in C# and you need to programmatically load a DjVu file, select certain pages, and save them as a multipage TIFF using Aspose.Imaging.
 * 5. When a digital library wants to provide users with downloadable TIFF versions of specific DjVu chapters without converting the entire document.
 */

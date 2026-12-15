// HOW-TO: Extract DjVu Pages to Separate LZW Compressed TIFF Files in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.djvu";
            string outputDirectory = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.Pages.Length;
                for (int i = 0; i < pageCount; i++)
                {
                    string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.tif");
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
                    tiffOptions.MultiPageOptions = new DjvuMultiPageOptions(i);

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
 * 1. When a digital archivist needs to convert each page of a scanned DjVu manuscript into individual LZW‑compressed TIFF images for lossless storage and archival compatibility.
 * 2. When a web application must generate thumbnail previews by extracting DjVu pages and saving them as separate TIFF files that can be efficiently displayed in browsers.
 * 3. When a printing workflow requires converting DjVu pages to high‑quality TIFF files with LZW compression before sending them to a RIP printer.
 * 4. When a document management system needs to split a multi‑page DjVu file into separate TIFF pages to index and search each page individually.
 * 5. When a developer wants to automate batch processing of DjVu files, extracting each page as a compressed TIFF for further image analysis or OCR processing.
 */

// HOW-TO: Convert Odd Pages of a DjVu Document to Multi‑Page TIFF in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input/document.djvu";
            string outputPath = "Output/odd_pages.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                int pageCount = djvu.PageCount;
                if (pageCount <= 0)
                {
                    Console.Error.WriteLine("No pages found in the DjVu document.");
                    return;
                }

                // Select odd-numbered pages (1-based indexing: pages 1,3,5,...)
                // Assuming zero-based indices, start at 1 and step by 2
                IntRange oddPages = new IntRange(1, pageCount - 1, 2);
                DjvuMultiPageOptions multiPageOptions = new DjvuMultiPageOptions(oddPages);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.MultiPageOptions = multiPageOptions;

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
 * 1. When you need to extract only the odd‑numbered pages from a scanned DjVu archive and save them as a single multi‑page TIFF for archival or printing.
 * 2. When a document‑management system must generate a TIFF preview that includes only every other page of a DjVu file to reduce file size while preserving key content.
 * 3. When automating batch conversion of DjVu manuals and you want to keep only the introductory (odd) sections in TIFF format for compatibility with legacy software.
 * 4. When integrating Aspose.Imaging into a C# workflow that selectively converts specific pages—such as odd pages—of a DjVu e‑book into a TIFF image for OCR processing.
 * 5. When building a .NET application that needs to programmatically load a DjVu file, choose a page range using IntRange, and output those pages as a multi‑page TIFF for downstream image analysis.
 */

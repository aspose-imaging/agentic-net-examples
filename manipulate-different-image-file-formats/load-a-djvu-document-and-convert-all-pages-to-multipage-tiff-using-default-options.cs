// HOW-TO: Convert DjVu Document to Multi‑Page TIFF in C# with Aspose.Imaging (Aspose.Imaging for .NET)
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
            string outputPath = "Output/document.tif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.MultiPageOptions = new DjvuMultiPageOptions();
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
 * 1. When you need to archive scanned books stored as DjVu files into a single multi‑page TIFF for long‑term preservation or printing.
 * 2. When a document management system requires TIFF images, and you must batch‑convert each page of a DjVu manuscript into one TIFF file using C#.
 * 3. When integrating Aspose.Imaging into a .NET workflow to transform DjVu technical drawings into a multi‑page TIFF that can be opened by legacy viewers.
 * 4. When creating a searchable PDF pipeline that first converts DjVu pages to a multi‑page TIFF before applying OCR in a C# application.
 * 5. When developing a desktop utility that consolidates multiple DjVu pages into a single TIFF for easy sharing with users who only support TIFF format.
 */

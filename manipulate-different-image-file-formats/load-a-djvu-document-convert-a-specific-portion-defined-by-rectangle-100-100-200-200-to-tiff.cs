// HOW-TO: Extract a Rectangular Region from DjVu and Save as TIFF in C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input/document.djvu";
        string outputPath = "Output/portion.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffDeflateRgb);
                tiffOptions.MultiPageOptions = new DjvuMultiPageOptions(0, new Rectangle(100, 100, 200, 200));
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
 * 1. When you need to generate a high‑resolution TIFF thumbnail of a specific area from a scanned DjVu document for archival or printing purposes.
 * 2. When a web service must extract a defined portion of a DjVu map image to embed it in a PDF report as a TIFF image.
 * 3. When an OCR pipeline requires converting only a selected region of a DjVu page to TIFF before text recognition to improve accuracy.
 * 4. When a desktop application allows users to select a region of a DjVu file and saves that selection as a compressed TIFF for further editing in Photoshop.
 * 5. When automating batch processing of DjVu files to extract consistent rectangular sections and store them as TIFF files for machine‑learning training data.
 */

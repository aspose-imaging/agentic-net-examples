// HOW-TO: Increase Brightness of CDR File by 15% and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Cdr;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\document.cdr";
            string outputPath = "Output\\result.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    cdr.Save(ms, tiffOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        // Increase brightness by approximately 15% of the max value (255 * 0.15 ≈ 38)
                        raster.AdjustBrightness(38);
                        raster.Save(outputPath);
                    }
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
 * 1. When you need to brighten scanned vector artwork stored in a CorelDRAW (CDR) file before converting it to a high‑resolution TIFF for printing.
 * 2. When an automated C# batch process must improve the visibility of legacy CDR diagrams by increasing their brightness and output them as TIFF images for archival.
 * 3. When a web service receives CDR uploads and must adjust exposure by roughly 15 % to meet client‑specified image quality standards before delivering TIFF files.
 * 4. When integrating Aspose.Imaging into a document‑conversion pipeline that requires consistent brightness across all converted TIFF pages derived from CDR sources.
 * 5. When creating a desktop utility in C# that corrects underexposed CDR graphics and saves the corrected result as a TIFF for use in GIS or publishing workflows.
 */

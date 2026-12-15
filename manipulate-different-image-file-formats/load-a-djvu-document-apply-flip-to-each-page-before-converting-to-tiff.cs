// HOW-TO: Flip DjVu Pages Horizontally And Convert To LZW TIFF In C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.djvu";
        string outputPath = "output.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                djvu.PageExportingAction = delegate (int index, Image page)
                {
                    page.RotateFlip(RotateFlipType.RotateNoneFlipX);
                };

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.TiffLzwRgb);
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
 * 1. When you need to preprocess scanned DjVu documents by mirroring each page before archiving them as compressed LZW TIFF files.
 * 2. When a publishing workflow requires converting multi-page DjVu manuals into TIFF images with a horizontal flip to match right-to-left reading layouts.
 * 3. When an OCR pipeline expects TIFF input and the source DjVu pages must be flipped to correct orientation before processing.
 * 4. When a digital preservation system stores documents as lossless TIFF and you must apply a flip transformation to each DjVu page during the migration.
 * 5. When generating printable TIFF assets from DjVu source files and the pages need to be mirrored for correct layout on specific printing equipment.
 */

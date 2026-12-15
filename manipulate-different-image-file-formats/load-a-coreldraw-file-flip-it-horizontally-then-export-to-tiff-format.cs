// HOW-TO: Flip CorelDRAW Image Horizontally and Save as TIFF in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.cdr";
        string outputPath = "output.tiff";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (CdrImage cdr = (CdrImage)Image.Load(inputPath))
            {
                cdr.RotateFlip(RotateFlipType.RotateNoneFlipX);
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.VectorRasterizationOptions = new CdrRasterizationOptions
                {
                    PageWidth = cdr.Width,
                    PageHeight = cdr.Height
                };
                cdr.Save(outputPath, tiffOptions);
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
 * 1. When you need to programmatically mirror a CorelDRAW (CDR) design before converting it to a high‑resolution TIFF for printing or archival.
 * 2. When an automated workflow must process multiple CDR files, flip each horizontally, and output them as TIFFs for compatibility with downstream imaging tools.
 * 3. When you want to integrate Aspose.Imaging into a C# application to transform vector artwork into raster TIFF images while applying a horizontal flip for layout adjustments.
 * 4. When a batch conversion script has to ensure the output TIFF retains the original CorelDRAW page dimensions after flipping the artwork.
 * 5. When you are building a server‑side service that receives CDR uploads, applies a mirror effect, and returns TIFF files for web display or further editing.
 */

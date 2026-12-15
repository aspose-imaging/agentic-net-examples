// HOW-TO: Increase Contrast of CDR Image and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.cdr";
        string outputPath = "output/output.tiff";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Failed to load image as RasterImage.");
                    return;
                }

                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.AdjustContrast(0.5f);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When you need to convert legacy CorelDRAW (CDR) files to high‑contrast TIFFs for print‑ready output in a C# application.
 * 2. When preparing archival copies of CDR graphics and want to enhance visibility by adjusting contrast before saving as TIFF.
 * 3. When batch‑processing a collection of CDR drawings to improve readability for OCR or document analysis by increasing contrast and exporting to TIFF.
 * 4. When integrating Aspose.Imaging into a .NET workflow to boost the contrast of vector illustrations before generating TIFF images for medical or technical documentation.
 * 5. When building a C# tool that automatically enhances the contrast of CDR artwork and stores the result in a lossless TIFF format for downstream publishing pipelines.
 */

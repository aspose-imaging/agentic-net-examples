// HOW-TO: Increase DNG Image Contrast by 30% and Save as TIFF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dng";
            string outputPath = "output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            var outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir ?? ".");

            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                raster.AdjustContrast(30f);
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                raster.Save(outputPath, tiffOptions);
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
 * 1. When a photographer needs to enhance the contrast of raw DNG files before archiving them as lossless TIFFs for print production.
 * 2. When a scientific imaging pipeline requires adjusting the visual contrast of DNG sensor data by a fixed percentage and storing the results in TIFF for downstream analysis.
 * 3. When a mobile app backend processes user‑uploaded raw photos, boosts their contrast, and converts them to TIFF to preserve quality for cloud storage.
 * 4. When a batch‑processing tool must automatically improve the readability of DNG images and output them in a widely supported TIFF format for legacy systems.
 * 5. When a developer integrates Aspose.Imaging into a C# service to programmatically modify raw image contrast and generate TIFF files for compliance reporting.
 */

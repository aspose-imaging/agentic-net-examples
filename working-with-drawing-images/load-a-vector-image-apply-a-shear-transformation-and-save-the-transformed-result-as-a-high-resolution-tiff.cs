// HOW-TO: Convert SVG To High‑Resolution LZW Compressed TIFF In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output/output.tif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.BitsPerSample = new ushort[] { 8, 8, 8 };
                tiffOptions.Compression = TiffCompressions.Lzw;
                tiffOptions.ResolutionUnit = TiffResolutionUnits.Inch;
                tiffOptions.Xresolution = new TiffRational(300);
                tiffOptions.Yresolution = new TiffRational(300);

                vectorImage.Save(outputPath, tiffOptions);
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
 * 1. When you need to generate print‑ready TIFF files from SVG logos for a publishing workflow using C#.
 * 2. When a web service must convert user‑uploaded vector graphics to high‑resolution TIFFs for archival storage with lossless LZW compression.
 * 3. When a desktop application requires batch processing of SVG diagrams into 300 dpi TIFF images for inclusion in PDF reports.
 * 4. When an automated build pipeline has to render vector assets as TIFFs with specific resolution and compression settings for quality control.
 * 5. When integrating Aspose.Imaging into a C# project to transform scalable graphics into TIFF format for downstream image analysis tools.
 */

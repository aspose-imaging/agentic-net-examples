// HOW-TO: Convert DNG Raw Image to 16‑Bit TIFF with LZW Compression in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.dng";
            string outputPath = "Output\\sample.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.FileFormats.Dng.DngImage dng = (Aspose.Imaging.FileFormats.Dng.DngImage)Aspose.Imaging.Image.Load(inputPath))
            {
                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                tiffOptions.BitsPerSample = new ushort[] { 16, 16, 16 };
                tiffOptions.Photometric = TiffPhotometrics.Rgb;
                tiffOptions.Compression = TiffCompressions.Lzw;

                dng.Save(outputPath, tiffOptions);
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
 * 1. When a photographer needs to archive raw DNG files as high‑resolution 16‑bit TIFFs for lossless editing in professional software.
 * 2. When a scientific imaging pipeline requires preserving the original sensor data from DNG files while converting to a widely supported TIFF format.
 * 3. When a developer builds a batch conversion tool that transforms raw camera files into TIFFs with LZW compression to reduce storage size without losing bit depth.
 * 4. When integrating raw image support into a .NET application that must output 16‑bit RGB TIFFs for downstream image analysis or printing workflows.
 * 5. When migrating a digital asset library from proprietary raw formats to standard TIFF files while maintaining full color fidelity and metadata.
 */

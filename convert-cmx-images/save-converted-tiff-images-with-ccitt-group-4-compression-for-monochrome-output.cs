// HOW-TO: Save TIFF as Monochrome CCITT Group 4 Compressed Image in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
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
        try
        {
            string inputPath = Path.Combine("Input", "input.tif");
            string outputPath = Path.Combine("Output", "output.tif");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (TiffOptions options = new TiffOptions(TiffExpectedFormat.Default))
                {
                    options.Compression = TiffCompressions.CcittFax4;
                    options.Photometric = TiffPhotometrics.MinIsWhite;
                    options.BitsPerSample = new ushort[] { 1 };
                    image.Save(outputPath, options);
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
 * 1. When you need to generate a small, black‑and‑white TIFF for fax transmission from a scanned document.
 * 2. When archiving scanned legal papers and want lossless monochrome compression to reduce storage space.
 * 3. When preparing images for OCR engines that require 1‑bit per pixel TIFF files with CCITT Group 4 compression.
 * 4. When converting multi‑page TIFFs to a single‑page, white‑background, 1‑bit TIFF for legacy printing systems.
 * 5. When creating compliant medical imaging files that must use CCITT Fax 4 compression for DICOM compatibility.
 */

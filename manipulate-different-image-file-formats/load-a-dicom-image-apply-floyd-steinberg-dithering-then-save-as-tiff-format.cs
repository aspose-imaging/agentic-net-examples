// HOW-TO: Convert DICOM to TIFF With Floyd Steinberg Dithering In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.dcm";
        string outputPath = "output/output.tiff";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.Dither(DitheringMethod.FloydSteinbergDithering, 1);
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
 * 1. When a medical imaging system must export DICOM scans as TIFF files for archival or printing, applying Floyd‑Steinberg dithering to preserve visual detail.
 * 2. When integrating radiology data into a document workflow that only accepts TIFF, and you need error‑diffusion dithering to reduce file size while maintaining contrast.
 * 3. When building a C# utility that converts DICOM images to a format compatible with legacy viewers, using Floyd‑Steinberg dithering to improve appearance on monochrome displays.
 * 4. When preparing DICOM images for a machine‑learning pipeline that requires TIFF input, and you want consistent dithering to standardize pixel patterns.
 * 5. When creating a batch conversion tool for a hospital PACS system that outputs TIFF files with Floyd‑Steinberg dithering to ensure consistent rendering across platforms.
 */

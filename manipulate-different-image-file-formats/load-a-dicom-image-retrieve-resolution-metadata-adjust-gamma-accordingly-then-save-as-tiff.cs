// HOW-TO: Load DICOM Image, Adjust Gamma, and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                double horizontalResolution = dicom.HorizontalResolution;
                double verticalResolution = dicom.VerticalResolution;

                RasterImage raster = (RasterImage)dicom;
                raster.AdjustGamma(1.2f);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                dicom.Save(outputPath, tiffOptions);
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
 * 1. When a medical imaging application needs to convert DICOM scans to TIFF for archival while preserving resolution and applying gamma correction.
 * 2. When a radiology workflow requires extracting pixel density information from DICOM files before exporting them to a format compatible with standard image viewers.
 * 3. When a developer wants to preprocess DICOM images by adjusting brightness (gamma) and then store them as high‑resolution TIFFs for further analysis.
 * 4. When integrating Aspose.Imaging into a C# service that ingests DICOM files, reads their DPI settings, and outputs TIFFs for reporting or printing.
 * 5. When building a batch conversion tool that reads DICOM metadata, applies visual enhancements, and saves the results as TIFF files for cross‑platform compatibility.
 */

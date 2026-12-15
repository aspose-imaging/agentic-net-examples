// HOW-TO: Load DICOM Image Reduce Contrast and Save as TIFF in C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input/input.dcm";
        string outputPath = "Output/output.tiff";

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
                image.AdjustContrast(0.8f);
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
 * 1. When a medical imaging application needs to lower the contrast of a DICOM scan before archiving it as a lossless TIFF file.
 * 2. When a radiology workflow requires converting DICOM images to TIFF while applying a uniform contrast reduction for better visualization on standard monitors.
 * 3. When a healthcare data pipeline must preprocess DICOM files by adjusting contrast and store the results in TIFF format for compatibility with non‑DICOM viewers.
 * 4. When a developer wants to automate batch processing of DICOM studies, decreasing contrast by a factor of 0.8 and exporting each image to TIFF for long‑term storage.
 * 5. When integrating Aspose.Imaging into a C# service that receives DICOM images, modifies their contrast, and returns TIFF files to downstream reporting tools.
 */

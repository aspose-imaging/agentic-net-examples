// HOW-TO: How To Convert DICOM To TIFF With Brightness And Contrast Adjustment In C# (Aspose.Imaging for .NET)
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new Aspose.Imaging.LoadOptions
            {
                BufferSizeHint = 64 * 1024 * 1024
            };

            using (DicomImage image = (DicomImage)Aspose.Imaging.Image.Load(inputPath, loadOptions))
            {
                image.AdjustBrightness(50);
                image.AdjustContrast(0.2f);

                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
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
 * 1. When a medical imaging application needs to display DICOM scans on standard viewers that only support TIFF, adjusting brightness and contrast for better visibility.
 * 2. When a radiology workflow requires batch conversion of large DICOM files to TIFF while managing memory usage with a buffer size hint.
 * 3. When a developer wants to preprocess DICOM images by enhancing contrast before archiving them in a TIFF format for long‑term storage.
 * 4. When integrating Aspose.Imaging into a C# service that receives DICOM uploads and must output printable TIFF files with corrected exposure.
 * 5. When creating a diagnostic report that combines DICOM images with other documents, needing the images saved as TIFF after brightness and contrast correction.
 */

// HOW-TO: Apply Median Filter to DICOM Image and Convert to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                dicom.Filter(dicom.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                PngOptions pngOptions = new PngOptions();
                dicom.Save(outputPath, pngOptions);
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
 * 1. When a medical imaging application needs to reduce speckle noise in a DICOM scan before exporting it as a PNG for web viewing.
 * 2. When a radiology workflow requires converting noisy DICOM files to lossless PNGs after applying a median filter to improve visual clarity.
 * 3. When a developer wants to preprocess DICOM images with a 3×3 median filter in C# before saving them as PNG thumbnails for a PACS viewer.
 * 4. When integrating Aspose.Imaging into a C# project to clean up DICOM images and generate PNG assets for reporting or documentation.
 * 5. When building a batch script that automatically denoises DICOM files and converts them to PNG format for machine‑learning model input.
 */

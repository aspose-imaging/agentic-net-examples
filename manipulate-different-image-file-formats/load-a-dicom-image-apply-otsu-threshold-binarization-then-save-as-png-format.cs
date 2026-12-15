// HOW-TO: Load DICOM Image Apply Otsu Threshold Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input\\image.dcm";
            string outputPath = "output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.BinarizeOtsu();
                var pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to convert a medical DICOM scan into a high‑contrast black‑and‑white PNG for quick visual review.
 * 2. When you want to automate batch processing of radiology images by applying Otsu binarization before archiving them as PNG files.
 * 3. When a diagnostic application requires a binary mask of a DICOM image to highlight regions of interest without storing the original format.
 * 4. When integrating a C# backend that extracts DICOM data and provides web‑friendly PNG thumbnails for patient portals.
 * 5. When performing image analysis that needs the DICOM image thresholded to two levels to simplify subsequent computer‑vision algorithms.
 */

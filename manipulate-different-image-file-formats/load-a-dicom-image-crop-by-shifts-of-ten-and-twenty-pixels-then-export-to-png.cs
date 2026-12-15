// HOW-TO: Crop DICOM Image By Pixel Offsets And Save As PNG In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.dcm";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                // Crop by shifts: left=10, right=10, top=20, bottom=20
                image.Crop(10, 10, 20, 20);

                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When a medical imaging application needs to remove border artifacts from a DICOM scan before converting it to a PNG for web display.
 * 2. When a radiology workflow requires extracting a central region of a DICOM file by trimming 10 pixels horizontally and 20 pixels vertically and then sharing the result as a PNG with clinicians.
 * 3. When a healthcare data pipeline must batch‑process DICOM files, crop unnecessary margins, and store the cleaned images in a lossless PNG format for archival.
 * 4. When a developer is building a diagnostic reporting tool that converts cropped DICOM slices to PNG thumbnails for inclusion in PDF reports.
 * 5. When integrating DICOM images into a mobile app, you need to crop the image to focus on the area of interest and convert it to PNG to reduce size and ensure compatibility.
 */

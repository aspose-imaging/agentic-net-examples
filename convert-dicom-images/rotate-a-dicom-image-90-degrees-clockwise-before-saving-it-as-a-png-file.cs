// HOW-TO: Rotate DICOM Image 90 Degrees Clockwise and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.dcm";
            string outputPath = "output.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
            {
                outputDir = Directory.GetCurrentDirectory();
            }
            Directory.CreateDirectory(outputDir);

            // Load DICOM image, rotate, and save as PNG
            using (DicomImage image = (DicomImage)Image.Load(inputPath))
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                PngOptions pngOptions = new PngOptions();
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
 * 1. When a medical imaging application needs to display DICOM scans in a standard viewer that only supports PNG, and the orientation must be corrected by rotating 90° clockwise.
 * 2. When a radiology workflow requires converting DICOM files to PNG thumbnails for web portals while ensuring the image orientation matches the original patient positioning.
 * 3. When a developer is building a reporting tool that extracts DICOM images, rotates them for proper layout, and embeds them in PDF reports as PNG.
 * 4. When integrating DICOM data into a machine‑learning pipeline that expects PNG inputs, and the source images need a 90‑degree clockwise rotation before preprocessing.
 * 5. When automating batch processing of DICOM studies to generate correctly oriented PNG assets for electronic health record (EHR) systems.
 */

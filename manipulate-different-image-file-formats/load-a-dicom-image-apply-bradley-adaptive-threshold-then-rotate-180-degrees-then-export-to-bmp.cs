// HOW-TO: Rotate DICOM Image 180 Degrees and Save as BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "image.dcm");
            string outputPath = Path.Combine("Output", "rotated.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                // Rotate 180 degrees
                dicom.RotateFlip(RotateFlipType.Rotate180FlipNone);

                // Save as BMP
                dicom.Save(outputPath, new BmpOptions());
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
 * 1. When a medical imaging application needs to reorient a DICOM scan for correct display and store it as a BMP for compatibility with legacy systems.
 * 2. When a developer wants to convert DICOM files to a widely supported bitmap format after applying a rotation to match patient positioning.
 * 3. When integrating Aspose.Imaging into a C# workflow that processes radiology images and requires them to be saved as BMP for further analysis in non‑DICOM tools.
 * 4. When building a batch script that normalizes the orientation of DICOM images and outputs them as BMP files for use in reporting or documentation.
 * 5. When a healthcare software needs to rotate scanned DICOM images by 180° and export them to BMP to embed in PDFs or other document formats.
 */

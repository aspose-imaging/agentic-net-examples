// HOW-TO: How To Flip A DICOM Image Vertically And Save As PNG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\image.dcm";
        string outputPath = "Output\\image.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                dicom.RotateFlip(Aspose.Imaging.RotateFlipType.RotateNoneFlipY);

                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                dicom.Save(outputPath, options);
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
 * 1. When a medical imaging system must convert DICOM scans to PNG for a web viewer and needs to correct the vertical orientation automatically.
 * 2. When generating radiology reports that embed PNG images, and the original DICOM files require a vertical flip to match the clinician’s view.
 * 3. When preparing DICOM data for a machine‑learning pipeline that only accepts PNG inputs and expects all images to be oriented top‑down.
 * 4. When creating lossless PNG thumbnails of DICOM studies for quick browsing in a .NET desktop application, ensuring the thumbnails are not upside down.
 * 5. When integrating DICOM files into a cross‑platform C# application that only supports standard image formats and must display the images with the correct vertical orientation.
 */

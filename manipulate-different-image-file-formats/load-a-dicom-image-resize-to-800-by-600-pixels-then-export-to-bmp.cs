// HOW-TO: Resize DICOM Image to 800x600 and Save as BMP in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        string inputPath = "input.dcm";
        string outputPath = "output/output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var dicomImage = Image.Load(inputPath) as DicomImage;
            if (dicomImage == null)
            {
                Console.Error.WriteLine("Failed to load DICOM image.");
                return;
            }

            dicomImage.Resize(800, 600);
            dicomImage.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a medical imaging application needs to convert high‑resolution DICOM scans into smaller BMP files for quick preview on a Windows desktop.
 * 2. When a radiology workflow requires batch‑processing DICOM files to a uniform 800×600 size before embedding them into a PDF report.
 * 3. When a healthcare integration service must transform DICOM images to BMP format for compatibility with legacy imaging hardware that only accepts BMP.
 * 4. When a developer builds a C# utility to downscale DICOM images for faster transmission over a network with limited bandwidth.
 * 5. When an electronic health record (EHR) system needs to generate thumbnail BMP images from DICOM studies for display in patient portals.
 */

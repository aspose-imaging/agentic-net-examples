// HOW-TO: Resize DICOM Image to Specific Dimensions and Convert to PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Dicom;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output\\output.png";
            int targetWidth = 800;
            int targetHeight = 600;

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Aspose.Imaging.Image.Load(inputPath))
            {
                dicom.Resize(targetWidth, targetHeight);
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
 * 1. When a medical imaging application needs to display DICOM scans as smaller PNG thumbnails on a web portal.
 * 2. When a radiology workflow requires converting high‑resolution DICOM files to a fixed 800×600 PNG size for inclusion in patient reports.
 * 3. When a desktop tool must batch‑process DICOM images, resize them to uniform dimensions, and save them as PNG for archival in a non‑DICOM system.
 * 4. When a telemedicine platform wants to reduce bandwidth by resizing DICOM images before sending them as PNGs to remote devices.
 * 5. When a C# service integrates Aspose.Imaging to transform DICOM scans into PNG format with exact width and height for machine‑learning preprocessing.
 */

// HOW-TO: Convert DICOM File To PNG Image In C# With Aspose.Imaging (Aspose.Imaging for .NET)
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
            string outputDirectory = "Output";
            string outputPath = Path.Combine(outputDirectory, "output.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicomImage = (DicomImage)Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                dicomImage.Save(outputPath, pngOptions);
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
 * 1. When a medical imaging application needs to display DICOM scans as standard PNG thumbnails for quick preview.
 * 2. When a healthcare web portal must generate PNG snapshots of DICOM files for patient reports.
 * 3. When a radiology workflow requires batch conversion of DICOM images to PNG for archival in a non‑DICOM archive.
 * 4. When a desktop tool needs to extract a PNG preview from a DICOM file to embed in a PDF document.
 * 5. When a developer wants to programmatically convert a single DICOM image to PNG for use in a Windows Forms UI.
 */

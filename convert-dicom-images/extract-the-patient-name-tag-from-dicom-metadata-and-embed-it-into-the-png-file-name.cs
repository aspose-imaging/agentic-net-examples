// HOW-TO: Convert DICOM Image to PNG and Save with Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Dicom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dcm";
            string outputDirectory = "Output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDirectory);

            using (DicomImage dicomImage = (DicomImage)Image.Load(inputPath))
            {
                string outputPath = Path.Combine(outputDirectory, "output.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (PngOptions pngOptions = new PngOptions())
                {
                    pngOptions.Source = new FileCreateSource(outputPath, false);
                    dicomImage.Save(outputPath, pngOptions);
                }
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
 * 1. When a medical imaging system needs to export DICOM scans as PNG files for web preview or reporting.
 * 2. When a radiology workflow requires converting DICOM images to a lossless PNG format for integration with non‑DICOM software.
 * 3. When a healthcare application must batch‑process DICOM files and store them as PNGs in a designated output folder.
 * 4. When a developer wants to use Aspose.Imaging to read DICOM data and generate PNG images without installing additional DICOM libraries.
 * 5. When an electronic health record platform needs to create PNG thumbnails from DICOM studies for display in patient portals.
 */

// HOW-TO: Load DICOM With Memory Buffer, Enhance Contrast, Export TIFF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.dcm";
            string outputPath = "Output\\image.tiff";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var loadOptions = new LoadOptions { BufferSizeHint = 1024 * 1024 };
            using (DicomImage image = (DicomImage)Image.Load(inputPath, loadOptions))
            {
                image.AdjustContrast(50);
                var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When a medical imaging application needs to read a DICOM scan, improve its visibility by increasing contrast, and store the result as a standard TIFF file for archiving or further analysis.
 * 2. When a radiology workflow requires converting large DICOM files to TIFF while using a buffered memory strategy to reduce RAM usage and speed up processing.
 * 3. When a developer builds a C# tool that prepares DICOM images for printing or reporting by adjusting contrast and saving them in a widely supported TIFF format.
 * 4. When integrating Aspose.Imaging into a PACS system to transform incoming DICOM studies into TIFFs with enhanced contrast for compatibility with non‑medical image viewers.
 * 5. When creating a batch conversion utility that processes DICOM images, applies a contrast boost, and outputs TIFF files for use in machine‑learning pipelines that expect TIFF inputs.
 */

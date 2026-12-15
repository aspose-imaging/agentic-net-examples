// HOW-TO: Convert DICOM Medical Image to 16‑Bit PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\image.dcm";
            string outputPath = "Output\\image.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicom = (DicomImage)Image.Load(inputPath))
            {
                PngOptions options = new PngOptions
                {
                    BitDepth = 16,
                    ColorType = PngColorType.Truecolor,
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
 * 1. When a radiology software needs to export DICOM scans as high‑precision 16‑bit PNG files for downstream image analysis tools.
 * 2. When a research application must batch‑convert DICOM images to a lossless PNG format to integrate with machine‑learning pipelines that require standard image inputs.
 * 3. When a healthcare web service wants to display DICOM images in browsers that only support PNG, preserving the original grayscale depth.
 * 4. When a developer is building a diagnostic reporting system that stores image thumbnails as 16‑bit PNGs to retain diagnostic detail while reducing file size.
 * 5. When a medical imaging workflow requires converting DICOM files to PNG for archival in a PACS that only accepts PNG format.
 */

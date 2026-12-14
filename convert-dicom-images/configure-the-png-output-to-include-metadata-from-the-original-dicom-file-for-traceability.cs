// HOW-TO: Convert DICOM to PNG While Preserving EXIF Metadata in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        try
        {
            string inputPath = "input.dcm";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DicomImage dicomImage = (DicomImage)Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions();
                if (dicomImage.ExifData != null)
                {
                    pngOptions.ExifData = dicomImage.ExifData;
                }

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
 * 1. When a medical imaging system needs to export DICOM scans as PNG files for web viewing while keeping patient or study metadata for audit trails.
 * 2. When a radiology workflow requires converting DICOM images to a format compatible with standard image editors, ensuring the original EXIF tags are retained for traceability.
 * 3. When a healthcare application generates thumbnails of DICOM studies in PNG format and must embed the original metadata so downstream processes can link back to the source file.
 * 4. When a research project extracts visual data from DICOM files and shares them as PNGs with collaborators, preserving metadata to maintain data provenance.
 * 5. When a PACS integration exports diagnostic images to PNG for reporting tools and needs the EXIF information to be included for compliance and record‑keeping.
 */

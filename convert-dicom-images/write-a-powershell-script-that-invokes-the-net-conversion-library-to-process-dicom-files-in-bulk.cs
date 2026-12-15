// HOW-TO: Bulk Convert DICOM Files to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

namespace DicomBulkConverter
{
    class Program
    {
        static void Main()
        {
            // Hardcoded input and output directories
            string inputDirectory = @"C:\InputDicom";
            string outputDirectory = @"C:\OutputImages";

            try
            {
                // Ensure the output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get all DICOM files in the input directory
                string[] dicomFiles = Directory.GetFiles(inputDirectory, "*.dcm");

                foreach (string inputPath in dicomFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Determine output path with .png extension
                    string outputPath = Path.Combine(
                        outputDirectory,
                        Path.GetFileNameWithoutExtension(inputPath) + ".png");

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load DICOM image and save as PNG
                    using (DicomImage image = (DicomImage)Image.Load(inputPath))
                    {
                        PngOptions options = new PngOptions();
                        image.Save(outputPath, options);
                    }

                    Console.WriteLine($"Converted: {inputPath} -> {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a hospital needs to export thousands of DICOM scans as PNGs for integration with a web‑based viewer.
 * 2. When a research lab wants to batch‑convert radiology images to a lossless format for machine‑learning preprocessing.
 * 3. When a PACS administrator must generate thumbnail PNGs from DICOM files for quick preview in a reporting tool.
 * 4. When a developer automates the migration of legacy DICOM archives to a standard image format for archival storage.
 * 5. When a medical imaging startup requires a script to transform incoming DICOM uploads into PNGs for downstream image analysis pipelines.
 */

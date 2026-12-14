// HOW-TO: Batch Convert DICOM to PNG in C# Skipping Corrupted Files (Aspose.Imaging for .NET)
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

namespace DicomBatchConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = "C:\\DICOMInput";
                string outputDirectory = "C:\\PNGOutput";

                // Ensure the base output directory exists
                Directory.CreateDirectory(outputDirectory);

                string[] dicomFiles = Directory.GetFiles(inputDirectory, "*.dcm", SearchOption.TopDirectoryOnly);
                foreach (var inputPath in dicomFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        continue;
                    }

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".png");

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    try
                    {
                        using (Image image = Image.Load(inputPath))
                        {
                            image.Save(outputPath, new PngOptions());
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Skipping corrupted file {inputPath}: {ex.Message}");
                    }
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
 * 1. When a hospital needs to export a large set of DICOM scans to PNG for viewing in standard image viewers while ensuring that any damaged files do not stop the process.
 * 2. When a research lab automates the conversion of radiology images to PNG for machine‑learning preprocessing and wants to log and skip unreadable DICOM files.
 * 3. When a medical imaging software vendor provides a utility that transforms patient DICOM files into web‑friendly PNG thumbnails without crashing on corrupted inputs.
 * 4. When a developer integrates Aspose.Imaging into a C# service that processes incoming DICOM uploads and must continue processing even if some files are incomplete or malformed.
 * 5. When an IT department creates a nightly batch job that converts archived DICOM files to PNG for backup verification, handling exceptions to avoid job failure.
 */

// HOW-TO: Batch Convert DICOM to PNG with Progress Reporting in C# (Aspose.Imaging for .NET)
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
                // Hardcoded input and output directories
                string inputDirectory = "InputDicom";
                string outputDirectory = "OutputPng";

                // Get all DICOM files in the input directory
                string[] dicomFiles = Directory.GetFiles(inputDirectory, "*.dcm");
                int totalFiles = dicomFiles.Length;
                if (totalFiles == 0)
                {
                    Console.WriteLine("No DICOM files found to convert.");
                    return;
                }

                // Progress reporter
                IProgress<int> progress = new Progress<int>(percent =>
                {
                    Console.WriteLine($"Progress: {percent}%");
                });

                for (int i = 0; i < totalFiles; i++)
                {
                    string inputPath = dicomFiles[i];
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".png";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    ConvertDicomToPng(inputPath, outputPath);

                    int percentComplete = (int)(((i + 1) / (double)totalFiles) * 100);
                    progress.Report(percentComplete);
                }

                Console.WriteLine("Batch conversion completed.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ConvertDicomToPng(string inputPath, string outputPath)
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a medical imaging application needs to convert a folder of DICOM scans to PNG thumbnails while showing conversion progress to the user.
 * 2. When a hospital's data pipeline must export radiology images to a web‑friendly format for integration with electronic health records.
 * 3. When a research project processes large batches of DICOM files and wants real‑time feedback on how many images have been converted.
 * 4. When a developer builds a command‑line tool that transforms diagnostic images into PNG for downstream AI analysis and needs progress updates.
 * 5. When an IT automation script migrates legacy DICOM archives to PNG for archival storage and wants to log conversion percentages.
 */

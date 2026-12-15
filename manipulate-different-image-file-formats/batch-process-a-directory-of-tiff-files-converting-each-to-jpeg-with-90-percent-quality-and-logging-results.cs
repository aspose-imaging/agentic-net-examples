// HOW-TO: Batch Convert TIFF Files to JPEG With 90% Quality in C# (Aspose.Imaging for .NET)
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

namespace TiffToJpegBatch
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\InputTiffs";
                string outputDirectory = @"C:\OutputJpegs";

                // Ensure output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Get all TIFF files in the input directory
                string[] tiffFiles = Directory.GetFiles(inputDirectory, "*.tif");

                foreach (string inputPath in tiffFiles)
                {
                    // Verify the input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Determine output file path (same name with .jpg extension)
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".jpg";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure the output directory for this file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load the TIFF image
                    using (Image image = Image.Load(inputPath))
                    {
                        // Set JPEG options with 90% quality
                        JpegOptions jpegOptions = new JpegOptions
                        {
                            Quality = 90
                        };

                        // Save as JPEG
                        image.Save(outputPath, jpegOptions);
                    }

                    // Log successful conversion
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
 * 1. When you need to automatically convert a large collection of scanned TIFF documents into smaller JPEG files for web publishing while preserving decent image quality.
 * 2. When a server‑side C# service must process incoming TIFF uploads and store them as JPEGs with a fixed 90 % compression to save storage space.
 * 3. When you want to migrate legacy medical imaging archives from TIFF to JPEG format in bulk, logging each conversion for audit purposes.
 * 4. When an automated build script has to generate preview JPEG thumbnails from high‑resolution TIFF assets before packaging a desktop application.
 * 5. When a digital asset management system requires a nightly job that scans a folder, converts all TIFF images to JPEG with consistent quality, and records the results to the console.
 */

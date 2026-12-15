// HOW-TO: Batch Convert TIFF Files to JPEG While Keeping Original Filenames in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output directories
            string inputDirectory = @"C:\InputTiffs";
            string outputDirectory = @"C:\OutputJpegs";

            // Get all TIFF files in the input directory
            string[] tiffFiles = Directory.GetFiles(inputDirectory, "*.tif");

            foreach (string inputPath in tiffFiles)
            {
                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Build output path preserving original filename with .jpg extension
                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".jpg");

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load the TIFF image
                using (TiffImage tiffImage = Image.Load(inputPath) as TiffImage)
                {
                    if (tiffImage == null)
                    {
                        Console.Error.WriteLine($"Unable to load TIFF image: {inputPath}");
                        return;
                    }

                    // Use the first frame for conversion
                    TiffFrame firstFrame = tiffImage.Frames[0];

                    // Set JPEG options (default quality)
                    JpegOptions jpegOptions = new JpegOptions();

                    // Save the frame as JPEG
                    firstFrame.Save(outputPath, jpegOptions);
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
 * 1. When you need to migrate a folder of scanned TIFF documents to JPEG for web publishing while retaining the original file names.
 * 2. When an automated workflow must convert multi‑page TIFF archives to single‑frame JPEG images for downstream processing in a .NET application.
 * 3. When a legacy system stores medical images as TIFF and you must generate JPEG thumbnails without altering the naming convention.
 * 4. When a batch image‑conversion utility is required to read TIFF files from a directory, apply default JPEG compression, and save them to another folder using Aspose.Imaging for C#.
 * 5. When you want to ensure that each converted JPEG is placed in a specific output directory and that the output path is created automatically if it does not exist.
 */

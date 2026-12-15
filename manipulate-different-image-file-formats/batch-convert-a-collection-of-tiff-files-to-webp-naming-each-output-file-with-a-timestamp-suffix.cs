// HOW-TO: Batch Convert TIFF Files to WebP with Timestamped Filenames in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output directories
            string inputDirectory = @"C:\InputTiff";
            string outputDirectory = @"C:\OutputWebP";

            // Get all TIFF files in the input directory
            string[] tiffFiles = Directory.GetFiles(inputDirectory, "*.tif*");

            foreach (string inputPath in tiffFiles)
            {
                // Verify the input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                // Load the TIFF image
                using (Image image = Image.Load(inputPath))
                {
                    // Create timestamp suffix
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");

                    // Build output file path with timestamp suffix
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputDirectory, $"{fileNameWithoutExt}_{timestamp}.webp");

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Save as WebP using default options
                    var webpOptions = new WebPOptions();
                    image.Save(outputPath, webpOptions);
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
 * 1. When you need to migrate a legacy archive of high‑resolution TIFF scans to smaller WebP files for faster web delivery while preserving unique timestamps.
 * 2. When an automated nightly job must convert newly added TIFF images to WebP and add a timestamp to avoid filename collisions.
 * 3. When a document management system requires all uploaded TIFF documents to be stored as WebP thumbnails with a timestamped name for version tracking.
 * 4. When you want to process a folder of medical imaging TIFF files and generate WebP copies with precise timestamps for audit logs.
 * 5. When a digital asset pipeline needs to batch‑convert TIFF assets to WebP and include a timestamp suffix to support incremental backups.
 */

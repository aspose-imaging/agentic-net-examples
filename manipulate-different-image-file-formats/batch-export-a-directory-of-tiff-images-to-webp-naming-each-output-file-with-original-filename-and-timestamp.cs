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

namespace BatchTiffToWebP
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputDirectory = @"C:\InputTiff";
                string outputDirectory = @"C:\OutputWebP";

                string[] files = Directory.GetFiles(inputDirectory, "*.*", SearchOption.TopDirectoryOnly);
                foreach (string inputPath in files)
                {
                    string ext = Path.GetExtension(inputPath).ToLowerInvariant();
                    if (ext != ".tif" && ext != ".tiff")
                        continue;

                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    using (Image image = Image.Load(inputPath))
                    {
                        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        string baseName = Path.GetFileNameWithoutExtension(inputPath);
                        string outputFileName = $"{baseName}_{timestamp}.webp";
                        string outputPath = Path.Combine(outputDirectory, outputFileName);

                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        WebPOptions options = new WebPOptions();
                        image.Save(outputPath, options);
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
 * 1. When you need to archive a collection of scanned TIFF documents as smaller WebP files while preserving the original name and adding a timestamp for version tracking.
 * 2. When a web application must serve legacy TIFF images in the modern WebP format to improve page load speed, and each output file must have a unique name to avoid caching conflicts.
 * 3. When an automated build or CI pipeline processes a folder of high‑resolution TIFF assets and converts them to WebP for inclusion in a mobile app, appending a timestamp to each file to ensure the latest assets are used.
 * 4. When a digital asset management system requires batch conversion of TIFF photos to WebP and needs the output filenames to include the conversion date and time for audit purposes.
 * 5. When a developer creates a scheduled task that periodically converts newly added TIFF images in a directory to WebP, naming each file with the original base name and a timestamp to prevent overwriting existing files.
 */

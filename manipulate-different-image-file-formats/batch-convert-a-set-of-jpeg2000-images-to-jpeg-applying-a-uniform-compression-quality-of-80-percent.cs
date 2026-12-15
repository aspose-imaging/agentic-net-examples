// HOW-TO: Batch Convert JPEG2000 Images to JPEG with 80% Quality in C# (Aspose.Imaging for .NET)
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

namespace BatchConvertJpeg2000ToJpeg
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = "input";
                string outputDirectory = "output";

                // Get all JPEG2000 files in the input directory
                string[] inputFiles = Directory.GetFiles(inputDirectory, "*.jp2");

                foreach (string inputPath in inputFiles)
                {
                    // Verify input file exists
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    // Prepare output path
                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".jpg";
                    string outputPath = Path.Combine(outputDirectory, outputFileName);

                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load JPEG2000 image and save as JPEG with quality 80
                    using (Image image = Image.Load(inputPath))
                    {
                        JpegOptions jpegOptions = new JpegOptions
                        {
                            Quality = 80
                        };
                        image.Save(outputPath, jpegOptions);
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
 * 1. When a developer needs to migrate a legacy archive of JPEG2000 files to standard JPEG format for web delivery while maintaining a consistent compression level.
 * 2. When an application must generate thumbnails or previews from high‑resolution JPEG2000 assets and store them as smaller JPEG files with a fixed quality setting.
 * 3. When a digital asset management system imports client‑supplied JPEG2000 photos and must re‑encode them to JPEG to ensure compatibility with downstream editors and browsers.
 * 4. When a batch processing script is required to prepare medical or satellite JPEG2000 images for printing or reporting by converting them to JPEG with an 80 percent quality factor.
 * 5. When a CI/CD pipeline needs to automatically convert newly added JPEG2000 resources to JPEG during build time to keep the final product size predictable.
 */

// HOW-TO: Convert PNG to JPEG with Quality Setting in C# (Aspose.Imaging for .NET)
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

namespace ImageConversionDemo
{
    class Program
    {
        static void Main()
        {
            // Hardcoded input and output file paths
            string inputPath = "input.png";
            string outputPath = "output.jpg";

            try
            {
                // Verify that the input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure the output directory exists
                string? outputDir = Path.GetDirectoryName(outputPath);
                Directory.CreateDirectory(outputDir ?? ".");

                // Load the source image using Aspose.Imaging
                // The Image class implements IDisposable, so we use a using statement for proper disposal
                using (Image image = Image.Load(inputPath))
                {
                    // Prepare JPEG save options
                    JpegOptions jpegOptions = new JpegOptions
                    {
                        // Example option: set quality to 90 (range 0-100)
                        Quality = 90
                    };

                    // Save the image in JPEG format to the output path
                    image.Save(outputPath, jpegOptions);
                }

                Console.WriteLine("Image conversion completed successfully.");
            }
            catch (Exception ex)
            {
                // Any unexpected errors are reported without crashing the application
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to reduce the file size of PNG assets for web pages by converting them to JPEG with a specific quality level.
 * 2. When an automated batch job must transform user‑uploaded PNG screenshots into JPEG for storage in a legacy system that only accepts JPEG.
 * 3. When a desktop application generates charts as PNG and you want to save them as JPEG to meet email attachment size limits.
 * 4. When migrating a photo library from lossless PNG to lossy JPEG while preserving acceptable visual quality using Aspose.Imaging in C#.
 * 5. When integrating image processing into a .NET service that validates the source file, creates the output folder, and safely disposes of image resources.
 */

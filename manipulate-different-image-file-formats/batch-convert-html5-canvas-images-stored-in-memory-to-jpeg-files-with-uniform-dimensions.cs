// HOW-TO: Batch Convert In-Memory HTML5 Canvas Images to JPEG with Fixed Size in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats;

namespace Html5CanvasBatchConverter
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputFolder = "input";
                string outputFolder = "output";

                // Desired uniform dimensions
                int targetWidth = 800;
                int targetHeight = 600;

                // Ensure the output base directory exists
                Directory.CreateDirectory(outputFolder);

                // Get all files from the input folder
                string[] inputFiles = Directory.GetFiles(inputFolder);

                foreach (string inputPath in inputFiles)
                {
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".jpg");

                    // Ensure the directory for the output file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    using (Image image = Image.Load(inputPath))
                    {
                        // Resize to the uniform dimensions
                        image.Resize(targetWidth, targetHeight, ResizeType.LanczosResample);

                        // Set JPEG options (optional quality setting)
                        JpegOptions jpegOptions = new JpegOptions
                        {
                            Quality = 90
                        };

                        // Save as JPEG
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
 * 1. When you need to process a collection of canvas screenshots saved as files and output them as uniformly sized JPEGs for a web gallery.
 * 2. When an application generates HTML5 canvas drawings on the server and you must batch resize and compress them before storing or sending to clients.
 * 3. When migrating legacy image assets from various formats to a standard JPEG format with consistent dimensions for a mobile app.
 * 4. When automating the preparation of product thumbnails from canvas exports to meet a fixed width and height requirement.
 * 5. When integrating Aspose.Imaging into a CI pipeline to ensure all canvas‑derived images are resized and saved as JPEGs with a specific quality setting.
 */

// HOW-TO: Batch Convert WebP Images to GIF in C# Using Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;

namespace BatchWebPToGif
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output directories
                string inputDirectory = @"C:\InputWebP";
                string outputDirectory = @"C:\OutputGIF";

                // Ensure the output directory exists
                Directory.CreateDirectory(outputDirectory);

                // Process each WebP file in the input directory
                foreach (string filePath in Directory.GetFiles(inputDirectory, "*.webp"))
                {
                    string inputPath = filePath;
                    if (!File.Exists(inputPath))
                    {
                        Console.Error.WriteLine($"File not found: {inputPath}");
                        return;
                    }

                    string outputPath = Path.Combine(
                        outputDirectory,
                        Path.GetFileNameWithoutExtension(inputPath) + ".gif");

                    // Ensure the output directory for this file exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Load the WebP image
                    using (WebPImage webpImage = new WebPImage(inputPath))
                    {
                        // Set GIF options (default options are sufficient for basic conversion)
                        GifOptions gifOptions = new GifOptions();

                        // Save as GIF
                        webpImage.Save(outputPath, gifOptions);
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
 * 1. When you need to convert a large collection of WebP assets to GIF for compatibility with browsers that only support GIF.
 * 2. When an automated build script must process all WebP files in a folder and generate GIF versions for email newsletters.
 * 3. When a desktop application has to re‑encode user‑uploaded WebP pictures into GIFs before saving them to a legacy system.
 * 4. When a migration tool moves image resources from a WebP‑based repository to a GIF‑based content management system in bulk.
 * 5. When a scheduled service scans a directory for new WebP files and creates corresponding GIF thumbnails for a media gallery.
 */

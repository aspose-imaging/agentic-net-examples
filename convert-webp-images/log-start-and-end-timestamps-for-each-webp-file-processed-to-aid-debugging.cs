// HOW-TO: Log Timestamps While Converting WebP Images to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string[] inputPaths = {
                @"input\image1.webp",
                @"input\image2.webp"
            };

            string[] outputPaths = {
                @"output\image1.png",
                @"output\image2.png"
            };

            for (int i = 0; i < inputPaths.Length; i++)
            {
                string inputPath = inputPaths[i];
                string outputPath = outputPaths[i];

                // Log start timestamp
                Console.WriteLine($"Processing started: {inputPath} at {DateTime.Now:O}");

                // Input file existence check
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Load WebP image
                using (WebPImage webpImage = (WebPImage)Image.Load(inputPath))
                {
                    // Ensure output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    // Save as PNG (or any desired raster format)
                    PngOptions pngOptions = new PngOptions();
                    webpImage.Save(outputPath, pngOptions);
                }

                // Log end timestamp
                Console.WriteLine($"Processing completed: {inputPath} at {DateTime.Now:O}");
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
 * 1. When you need to track how long each WebP‑to‑PNG conversion takes for performance monitoring.
 * 2. When debugging batch image processing pipelines and want to know exactly when each file started and finished.
 * 3. When generating logs for audit trails to verify that specific WebP files were successfully transformed.
 * 4. When integrating image conversion into an automated build or CI system that requires timestamped output for reporting.
 * 5. When troubleshooting missing or corrupted PNG results by comparing start and end times of each WebP conversion.
 */

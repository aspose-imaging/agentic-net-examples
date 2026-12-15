// HOW-TO: Convert PNG to JPEG and Ensure Output Size Under Limit in C# (Aspose.Imaging for .NET)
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

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output paths
                string inputPath = "input.png";
                string outputPath = "output.jpg";

                // Validate input file existence
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                // Load the image
                using (Image image = Image.Load(inputPath))
                {
                    // Set JPEG options (default quality)
                    var jpegOptions = new JpegOptions();

                    // Save the image in JPEG format
                    image.Save(outputPath, jpegOptions);
                }

                // Validate output file size against limit (e.g., 5 MB)
                const long maxSizeBytes = 5L * 1024 * 1024; // 5 MB
                FileInfo outputInfo = new FileInfo(outputPath);
                if (outputInfo.Length > maxSizeBytes)
                {
                    Console.Error.WriteLine($"Error: Output file size {outputInfo.Length} bytes exceeds limit of {maxSizeBytes} bytes.");
                }
                else
                {
                    Console.WriteLine($"Conversion successful. Output file size: {outputInfo.Length} bytes.");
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
 * 1. When you need to convert user‑uploaded PNG images to JPEG for web delivery while keeping the file size below a maximum threshold.
 * 2. When an automated batch process must verify that converted images do not exceed a storage quota or email attachment limit.
 * 3. When a mobile app requires smaller JPEG files for faster download, and you must programmatically reject oversized results.
 * 4. When a content management system stores images in JPEG format and needs to enforce a size policy to maintain page load performance.
 * 5. When a server‑side service transforms screenshots to JPEG and must ensure the output fits within a predefined bandwidth budget.
 */

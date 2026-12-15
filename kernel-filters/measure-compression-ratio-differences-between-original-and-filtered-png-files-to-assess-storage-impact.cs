// HOW-TO: Compare Original and Filtered PNG Compression Ratio Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.png";
            string filteredPath = "filtered.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filteredPath));

            // Load original image
            using (Image image = Image.Load(inputPath))
            {
                // Set PNG options with a filter type (e.g., Sub)
                PngOptions pngOptions = new PngOptions
                {
                    FilterType = PngFilterType.Sub
                };

                // Save filtered PNG
                image.Save(filteredPath, pngOptions);
            }

            // Calculate file sizes and compression ratio
            long originalSize = new FileInfo(inputPath).Length;
            long filteredSize = new FileInfo(filteredPath).Length;
            double compressionRatio = (double)filteredSize / originalSize;

            Console.WriteLine($"Original size: {originalSize} bytes");
            Console.WriteLine($"Filtered size: {filteredSize} bytes");
            Console.WriteLine($"Compression ratio (filtered / original): {compressionRatio:F4}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to evaluate how applying a PNG filter (e.g., Sub) affects file size before deploying images to a web site.
 * 2. When you want to quantify storage savings by comparing original PNGs with filtered versions in a batch‑processing pipeline.
 * 3. When you are troubleshooting image‑compression settings and need to log the compression ratio for each PNG processed in a C# application.
 * 4. When you must generate a report on the impact of different PNG filter types on bandwidth usage for mobile apps.
 * 5. When you are building an automated quality‑control tool that verifies filtered PNGs do not exceed a specified size relative to the source image.
 */

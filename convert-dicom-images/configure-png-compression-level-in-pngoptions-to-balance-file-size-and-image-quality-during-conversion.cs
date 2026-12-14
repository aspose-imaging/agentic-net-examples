// HOW-TO: Set Balanced PNG Compression Level When Converting BMP to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.bmp";
            string outputPath = "output/output.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the source image
            using (Image image = Image.Load(inputPath))
            {
                // Configure PNG options with a balanced compression level
                var pngOptions = new PngOptions
                {
                    // Compression level range is 0 (none) to 9 (maximum). 6 offers a good trade‑off.
                    CompressionLevel = 6,
                    // Optional: use an adaptive filter for better compression
                    FilterType = PngFilterType.Adaptive
                };

                // Save the image as PNG using the configured options
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to shrink BMP files for web use while keeping visual quality, you can convert them to PNG with a moderate compression level in C#.
 * 2. When generating thumbnails for a photo gallery, applying a balanced PNG compression ensures the images remain lightweight yet crisp.
 * 3. When exporting scanned documents from a desktop application, using a PNG filter and a specific compression level reduces file size without losing detail.
 * 4. When batch‑processing legacy bitmap assets, setting the PNG compression level provides consistent, optimized output for all images.
 * 5. When integrating image conversion into a .NET service that stores images in the cloud, configuring PngOptions with a chosen compression level lowers storage costs while preserving fidelity.
 */

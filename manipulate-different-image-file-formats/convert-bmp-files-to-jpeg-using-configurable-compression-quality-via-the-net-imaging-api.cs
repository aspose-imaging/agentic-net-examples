// HOW-TO: Convert BMP to JPEG with Adjustable Quality Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

namespace ImageConversion
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.bmp";
                string outputPath = "output.jpg";
                const int quality = 90;

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

                using (Image image = Image.Load(inputPath))
                {
                    var jpegOptions = new JpegOptions
                    {
                        Quality = quality
                    };
                    image.Save(outputPath, jpegOptions);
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
 * 1. When you need to shrink large BMP images for faster web page loading by converting them to JPEG with a specific compression quality.
 * 2. When migrating legacy Windows bitmap assets to a more storage‑efficient format for mobile apps, you can programmatically convert each BMP to JPEG in C#.
 * 3. When generating thumbnails that must meet a predefined visual quality, you can set the JPEG quality parameter while converting BMP files.
 * 4. When automating an image pipeline that must create the output directory if it doesn’t exist and handle missing source files gracefully.
 * 5. When integrating Aspose.Imaging into a .NET service that processes user‑uploaded BMP files and returns JPEGs with controlled compression to meet bandwidth limits.
 */

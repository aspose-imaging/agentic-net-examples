// HOW-TO: Rotate an Image 33 Degrees with Gray Background and Save as BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.jpg";
            string outputPath = "output/output.bmp";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached)
                        image.CacheData();

                    image.Rotate(33.0f, true, Aspose.Imaging.Color.Gray);
                    BmpOptions options = new BmpOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };
                    image.Save(outputPath, options);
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
 * 1. When you need to generate a BMP thumbnail of a JPEG photo rotated by a specific angle for a printing layout.
 * 2. When an application must correct the orientation of scanned images by rotating them 33 degrees and fill empty corners with a gray background before archival.
 * 3. When a batch process creates BMP assets from user‑uploaded JPEGs with a fixed rotation for a game’s sprite sheet.
 * 4. When you want to programmatically apply a custom rotation to an image and preserve the result in a lossless BMP format for further analysis.
 * 5. When a reporting tool requires rotated images with a uniform gray background to be embedded in PDF documents generated from C# code.
 */

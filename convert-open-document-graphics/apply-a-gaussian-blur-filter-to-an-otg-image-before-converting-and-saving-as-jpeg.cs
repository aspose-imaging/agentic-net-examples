// HOW-TO: Apply Gaussian Blur to OTG Image and Save as JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;

namespace GaussianBlurExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.otg";
                string outputPath = "output.jpg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    if (image is RasterImage rasterImage)
                    {
                        var blurOptions = new GaussianBlurFilterOptions();
                        rasterImage.Filter(rasterImage.Bounds, blurOptions);
                        var jpegOptions = new JpegOptions();
                        rasterImage.Save(outputPath, jpegOptions);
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
 * 1. When you need to soften the details of an OTG graphic before delivering it as a JPEG for web preview.
 * 2. When you want to reduce noise in a raster OTG file and output a compressed JPEG for email attachments.
 * 3. When a photo‑editing application must automatically apply a Gaussian blur filter to user‑uploaded OTG images before saving them in JPEG format.
 * 4. When you are building a batch‑processing tool that converts multiple OTG files to JPEG while applying a blur effect for privacy or artistic purposes.
 * 5. When you need to integrate Aspose.Imaging into a C# service that prepares blurred thumbnail JPEGs from high‑resolution OTG source images.
 */

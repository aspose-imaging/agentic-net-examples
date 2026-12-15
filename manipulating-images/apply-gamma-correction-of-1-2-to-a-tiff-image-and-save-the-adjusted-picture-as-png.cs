// HOW-TO: Apply Gamma Correction to TIFF and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = @"Input\sample.tif";
            string outputPath = @"Output\adjusted.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.AdjustGamma(1.2f);

                using (PngOptions pngOptions = new PngOptions())
                {
                    image.Save(outputPath, pngOptions);
                }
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
 * 1. When you need to brighten a scanned TIFF document by applying a 1.2 gamma curve before converting it to a web‑friendly PNG.
 * 2. When a medical imaging system outputs TIFF files that require gamma adjustment for accurate display on monitors and must be saved as PNG for integration with a reporting tool.
 * 3. When an archival workflow converts high‑resolution TIFF photographs to PNG thumbnails and wants to improve contrast with gamma correction.
 * 4. When a batch process must normalize the brightness of TIFF assets from a legacy system and store the results as lossless PNG files for a mobile app.
 * 5. When a document management application needs to apply gamma correction to user‑uploaded TIFF images to enhance readability before exporting them as PNG for preview.
 */

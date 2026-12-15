// HOW-TO: Convert JPEG Image to Grayscale and Save with Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\image.jpg";
            string outputPath = "Output\\image_grayscale.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterCachedImage raster = image as RasterCachedImage;
                if (raster != null)
                {
                    if (!raster.IsCached) raster.CacheData();
                    raster.Grayscale();
                }

                JpegOptions options = new JpegOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to generate black‑and‑white versions of user‑uploaded JPEG photos for printing or archival purposes.
 * 2. When a web application must reduce file size by converting color JPEGs to grayscale before serving them to bandwidth‑limited clients.
 * 3. When an image‑processing pipeline requires all JPEG assets to share a consistent grayscale color space for computer‑vision analysis.
 * 4. When you want to batch‑process product catalog images, converting each JPEG to grayscale while preserving EXIF data using C#.
 * 5. When a desktop utility must ensure a JPEG is cached, transformed to grayscale, and saved with default JPEG options for downstream workflows.
 */

// HOW-TO: Batch Dither TIFF Images to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output directories
            string inputFolder = @"C:\Images\Input";
            string outputFolder = @"C:\Images\Output";

            // Get all files in the input folder
            string[] files = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);
            foreach (string filePath in files)
            {
                string extension = Path.GetExtension(filePath).ToLowerInvariant();
                if (extension != ".tif" && extension != ".tiff")
                    continue; // Skip non‑TIFF files

                string inputPath = filePath;
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    if (image is RasterImage rasterImage)
                    {
                        // Apply Floyd‑Steinberg dithering with 8‑bit palette (256 colors)
                        rasterImage.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                    }
                    else
                    {
                        // If the image is not a raster image, skip processing
                        continue;
                    }

                    string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".png";
                    string outputPath = Path.Combine(outputFolder, outputFileName);

                    // Ensure the output directory exists
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                    var pngOptions = new PngOptions();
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
 * 1. When you need to convert a large collection of high‑resolution TIFF scans into web‑friendly PNGs while applying Floyd‑Steinberg dithering to reduce the color palette.
 * 2. When a document‑management system stores scanned pages as TIFF and you must generate low‑size PNG thumbnails for faster preview.
 * 3. When an archival workflow requires batch processing of TIFF files to PNG with 256‑color dithering to preserve visual quality on devices with limited color depth.
 * 4. When you are building a C# utility that automatically processes incoming TIFF files in a folder and outputs PNGs for downstream image‑analysis pipelines.
 * 5. When you want to ensure non‑raster TIFF files are skipped and only raster images are dithered and saved as PNG using Aspose.Imaging.
 */

// HOW-TO: Convert ODG to BMP and Apply Threshold Binarization in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.FileFormats.OpenDocument;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.bmp");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                using (BmpOptions bmpOptions = new BmpOptions())
                {
                    image.Save(outputPath, bmpOptions);
                }
            }

            using (Image bmpImage = Image.Load(outputPath))
            {
                RasterCachedImage raster = (RasterCachedImage)bmpImage;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.BinarizeFixed(128);
                raster.Save(outputPath);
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
 * 1. When you need to transform an OpenDocument graphic (ODG) into a BMP file for legacy Windows applications.
 * 2. When you must generate a black‑and‑white version of a diagram by applying a fixed threshold to simplify OCR processing.
 * 3. When a reporting system requires BMP images with binary pixel data to reduce file size for fast transmission.
 * 4. When converting vector drawings to raster format before performing pixel‑level analysis such as edge detection.
 * 5. When automating batch conversion of ODG assets to BMP and applying a uniform threshold for consistent visual appearance across a web portal.
 */

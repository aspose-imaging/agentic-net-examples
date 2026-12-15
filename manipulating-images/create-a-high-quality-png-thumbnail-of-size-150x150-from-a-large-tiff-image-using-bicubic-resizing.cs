// HOW-TO: Create 150x150 PNG Thumbnail From Large TIFF In C# (Aspose.Imaging for .NET)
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
    static void Main(string[] args)
    {
        string inputPath = "Input\\large.tif";
        string outputPath = "Output\\thumbnail.png";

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
                image.Resize(150, 150, ResizeType.NearestNeighbourResample);
                PngOptions options = new PngOptions();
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
 * 1. When you need to generate small preview images for high‑resolution TIFF files in a web gallery.
 * 2. When you want to convert scanned document pages stored as TIFF into lightweight PNG thumbnails for faster loading.
 * 3. When an application must display product catalog images stored as TIFF but requires uniform 150 × 150 icons.
 * 4. When you are building a PDF preview tool that extracts a PNG thumbnail from each multi‑page TIFF.
 * 5. When you need to automate batch processing of large TIFF assets to create consistent PNG thumbnails for a content management system.
 */

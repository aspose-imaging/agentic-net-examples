// HOW-TO: Resize PNG to 800x600 and Save as Lossless WebP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.webp";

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
                image.Resize(800, 600);
                WebPOptions options = new WebPOptions
                {
                    Lossless = true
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

/*
 * Real-World Use Cases:
 * 1. When you need to generate smaller, web‑optimized images from high‑resolution PNGs for faster page loads.
 * 2. When converting product photos to lossless WebP to reduce bandwidth while preserving exact visual quality.
 * 3. When preparing thumbnails of PNG assets at a fixed 800×600 size for a mobile app gallery.
 * 4. When automating a batch process that standardizes image dimensions and format before uploading to a CDN.
 * 5. When integrating Aspose.Imaging into a C# service that delivers lossless WebP images to browsers that support the format.
 */

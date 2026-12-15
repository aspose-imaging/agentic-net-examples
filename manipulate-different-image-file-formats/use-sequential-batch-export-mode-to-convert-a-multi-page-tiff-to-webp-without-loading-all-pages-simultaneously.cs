// HOW-TO: Convert Multi‑Page TIFF to WebP Using Sequential Export in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input/multipage.tif";
            string outputPath = "Output/converted.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipageImage)
                {
                    multipageImage.PageExportingAction = (int pageIndex, Image page) =>
                    {
                        if (page is RasterImage raster)
                        {
                            if (!raster.IsCached) raster.CacheData();
                        }
                    };

                    WebPOptions options = new WebPOptions
                    {
                        Lossless = false,
                        Quality = 80
                    };

                    image.Save(outputPath, options);
                }
                else
                {
                    Console.Error.WriteLine("Input image is not a multipage image.");
                    return;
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
 * 1. When you need to generate a single WebP file from a large multi‑page TIFF without exhausting memory.
 * 2. When processing scanned documents page by page and delivering them as a compressed WebP for web display.
 * 3. When converting archival TIFF image sets to WebP in a server‑side C# service while preserving quality settings.
 * 4. When building a batch image pipeline that must handle TIFFs with many pages and output a WebP using Aspose.Imaging.
 * 5. When creating thumbnails or preview images from each TIFF page on the fly without loading the entire file into RAM.
 */

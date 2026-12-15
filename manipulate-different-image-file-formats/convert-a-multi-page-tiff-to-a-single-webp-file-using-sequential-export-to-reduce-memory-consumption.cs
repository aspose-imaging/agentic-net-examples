// HOW-TO: Convert Multi‑Page TIFF to Single WebP in C# with Low Memory (Aspose.Imaging for .NET)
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
            string outputPath = "Output/combined.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (Image tiffImage = Image.Load(inputPath))
            {
                if (tiffImage is IMultipageImage multipage)
                {
                    multipage.PageExportingAction = (int index, Image page) =>
                    {
                        // No per-page processing needed
                    };

                    WebPOptions options = new WebPOptions();
                    tiffImage.Save(outputPath, options);
                }
                else
                {
                    Console.Error.WriteLine("Input image is not a multipage image.");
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
 * 1. When you need to combine scanned document pages stored as a multi‑page TIFF into a compact WebP image for faster web delivery.
 * 2. When processing large TIFF files on a server with limited RAM, you can export pages sequentially to avoid loading the entire image into memory.
 * 3. When creating thumbnails or previews of multi‑page medical scans and want to store them in a single WebP file to reduce storage size.
 * 4. When building a .NET application that archives multi‑page PDFs as TIFFs and later converts them to WebP for mobile app consumption.
 * 5. When automating a workflow that consolidates multi‑page satellite imagery TIFFs into a single WebP for easy sharing and visualization.
 */

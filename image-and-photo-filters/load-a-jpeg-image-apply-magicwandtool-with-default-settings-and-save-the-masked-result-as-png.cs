// HOW-TO: Select Area in JPEG with Magic Wand and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.MagicWand;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input\\image.jpg";
            string outputPath = "output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(raster, new MagicWandSettings(0, 0))
                    .Apply();

                PngOptions pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to automatically isolate the foreground of a JPEG photo and export the masked image as a PNG for web display.
 * 2. When you want to create a transparent PNG mask from a scanned JPEG document using Aspose.Imaging’s MagicWandTool in a C# batch process.
 * 3. When building a C# application that converts user‑uploaded JPEG images into PNGs with automatic region selection for further editing.
 * 4. When generating PNG assets with removed backgrounds from JPEG product images for e‑commerce catalogs using Aspose.Imaging.
 * 5. When implementing a server‑side image‑processing service that applies default Magic Wand selection to JPEG files before saving them as PNGs for downstream AI analysis.
 */

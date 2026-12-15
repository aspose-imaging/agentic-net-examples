// HOW-TO: Combine Multiple Magic Wand Selections with Feathering in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output/output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(10, 10))
                    .Union(new MagicWandSettings(50, 50))
                    .Union(new MagicWandSettings(100, 100))
                    .GetFeathered(new FeatheringSettings() { Size = 8 })
                    .Apply();

                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to merge several non‑contiguous areas of a PNG image into a single mask and smooth the edges for a seamless cut‑out.
 * 2. When creating a composite graphic where three separate regions are selected with a magic wand and a soft feather of radius 8 is required before exporting.
 * 3. When automating background removal in batch processing and you must combine multiple wand selections and apply feathering to avoid harsh borders.
 * 4. When developing a photo‑editing tool that lets users pick multiple points, unions the selections, and adds a gentle blur to the selection edge before saving.
 * 5. When preparing images for web publishing and you want to programmatically select, unite, and feather specific parts of a raster image to improve visual quality.
 */

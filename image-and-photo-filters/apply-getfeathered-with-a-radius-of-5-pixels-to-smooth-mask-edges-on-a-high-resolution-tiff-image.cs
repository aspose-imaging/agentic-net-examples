// HOW-TO: Apply Feathered Edge Smoothing to TIFF Mask with Magic Wand in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output.tif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int centerX = image.Width / 2;
                int centerY = image.Height / 2;

                MagicWandTool.Select(image, new MagicWandSettings(centerX, centerY))
                    .GetFeathered(new FeatheringSettings() { Size = 5 })
                    .Apply();

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                image.Save(outputPath, tiffOptions);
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
 * 1. When preparing a high‑resolution scanned document for printing, you can smooth the selection mask edges to avoid harsh borders using Aspose.Imaging’s feathering feature.
 * 2. When creating GIS raster overlays, feathering the mask around a central region prevents visual artifacts when compositing TIFF layers.
 * 3. When automating photo‑editing workflows, applying a 5‑pixel feather to a magic‑wand selection helps blend cut‑out subjects seamlessly into new backgrounds.
 * 4. When developing a medical imaging application, smoothing mask edges on large TIFF scans improves the accuracy of region‑of‑interest analysis.
 * 5. When building a batch‑processing tool for archival TIFF files, using GetFeathered ensures consistent edge softening across all images before saving.
 */

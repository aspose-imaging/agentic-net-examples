// HOW-TO: Refine Complex Edge Mask With Subtract And Feathering In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output\\result.png";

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
                MagicWandTool.Select(image, new MagicWandSettings(100, 100))
                    .Subtract(new MagicWandSettings(120, 120) { Threshold = 30 })
                    .Subtract(new RectangleMask(50, 50, 200, 200))
                    .GetFeathered(new FeatheringSettings() { Size = 5 })
                    .Apply();

                image.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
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
 * 1. When you need to remove the background of a PNG image with irregular borders and smooth the selection edge using the Magic Wand Subtract and feathering methods.
 * 2. When you want to combine several subtraction masks to isolate a complex object before saving the result as a transparent PNG.
 * 3. When you must refine a selection around a detailed silhouette by subtracting a rectangular region and applying a soft feathered edge for seamless compositing.
 * 4. When creating an automated C# image‑processing pipeline that requires precise mask adjustments and feathered edges to avoid jagged artifacts in the output PNG.
 * 5. When building a batch tool that processes scanned documents, removes unwanted margins with Subtract, and adds a gentle feather to the mask to improve OCR accuracy.
 */

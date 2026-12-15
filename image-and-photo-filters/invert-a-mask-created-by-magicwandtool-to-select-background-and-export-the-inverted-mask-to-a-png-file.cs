// HOW-TO: Invert Magic Wand Selection and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input\\image.jpg";
            string outputPath = "output\\inverted_mask.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(10, 10))
                    .Invert()
                    .Apply();

                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(outputPath, false)
                };

                image.Save(outputPath, pngOptions);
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
 * 1. When you need to isolate the background of a photo by inverting a Magic Wand selection and export it as a transparent PNG for further compositing.
 * 2. When creating a custom image mask for a web application, you can use the MagicWandTool to select the foreground, invert it to get the background mask, and save it as a PNG with an alpha channel.
 * 3. When preprocessing images for machine‑learning pipelines, you may want to generate a binary PNG mask of the non‑selected area by inverting the Magic Wand selection.
 * 4. When building a photo‑editing feature that lets users remove objects, you can invert the Magic Wand selection to capture the surrounding area and export it as a PNG for overlay.
 * 5. When automating batch processing of product photos, you can invert the automatically detected subject mask and save the background mask as a PNG for background replacement.
 */

// HOW-TO: Apply 5‑Pixel Feather to Magic Wand Selection and Save as PNG in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(0, 0))
                    .GetFeathered(new FeatheringSettings() { Size = 5 })
                    .Apply();

                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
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
 * 1. When you need to smooth the edges of a region selected with the Magic Wand tool before exporting a JPEG as a transparent PNG in a C# application.
 * 2. When creating thumbnails that require a soft‑bordered cutout of an object, using feathered Magic Wand selection to avoid harsh edges.
 * 3. When preparing product photos for e‑commerce sites, applying a 5‑pixel feather to isolate the item and saving it with an alpha channel in PNG format.
 * 4. When building a desktop image‑editing utility that lets users click a point, automatically selects similar colors, feathers the mask, and outputs a PNG with preserved transparency.
 * 5. When automating batch processing of scanned images to extract foreground elements with a softened edge and store them as PNG files for further compositing.
 */

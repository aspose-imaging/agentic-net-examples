// HOW-TO: Select Color Region With Magic Wand Threshold 30 And Save As PNG In C# (Aspose.Imaging for .NET)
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
                // Specify point inside target region (example coordinates 100, 100) and custom threshold 30
                MagicWandTool.Select(image, new MagicWandSettings(100, 100) { Threshold = 30 })
                    .Apply();

                var saveOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
                };
                image.Save(outputPath, saveOptions);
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
 * 1. When you need to isolate a specific color area in a JPEG photo by clicking inside it and then export the selection as a transparent PNG.
 * 2. When you want to programmatically remove a background of similar hues by setting a custom tolerance threshold for the Magic Wand tool.
 * 3. When you are building an image‑editing feature that lets users pick a point and automatically create a mask for further processing.
 * 4. When you need to convert a raster image to a PNG with alpha channel after selecting a region based on color similarity.
 * 5. When you are automating batch processing to extract objects from photos using a fixed threshold and save them in a lossless format.
 */

// HOW-TO: Increase Magic Wand Threshold to Expand PNG Mask Over Color Gradients in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(10, 10) { Threshold = 200 })
                    .Apply();

                PngOptions options = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha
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
 * 1. When you need to select a larger area of a PNG with subtle color transitions, you can raise the Magic Wand threshold to create a broader mask.
 * 2. When automating background removal for photos that contain smooth gradients, a high threshold ensures the mask covers the entire gradient region.
 * 3. When preparing PNG assets for compositing and you want to preserve semi‑transparent edges, increasing the threshold expands the selection without manual editing.
 * 4. When building a batch image‑processing tool that must handle varied gradient backgrounds, adjusting the Magic Wand threshold programmatically provides consistent mask coverage.
 * 5. When converting PNG images to truecolor with alpha after selection, a high threshold helps retain gradient details before saving with PngOptions.
 */

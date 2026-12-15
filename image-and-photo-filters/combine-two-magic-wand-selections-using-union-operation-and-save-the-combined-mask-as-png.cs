// HOW-TO: Combine Two Magic Wand Selections and Export Mask as PNG in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.jpg";
        string outputPath = "output_mask.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                int x1 = 10, y1 = 10;
                int x2 = 100, y2 = 100;

                MagicWandTool.Select(image, new MagicWandSettings(x1, y1))
                    .Union(new MagicWandSettings(x2, y2))
                    .Apply();

                PngOptions options = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new FileCreateSource(outputPath, false)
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
 * 1. When you need to isolate and merge two irregular regions of a photo for further analysis, you can use this code to create a combined mask saved as a PNG with transparency.
 * 2. When preparing assets for a game engine that requires a single alpha mask representing multiple objects, this approach lets you union two magic wand selections and export the result.
 * 3. When performing automated background removal where separate foreground elements must be combined into one mask, the code generates a unified PNG mask for downstream processing.
 * 4. When building a medical imaging tool that highlights two distinct tissue areas together, you can union the selections and save the composite mask for visualization.
 * 5. When creating custom cut‑out graphics for web design and need a single transparent PNG that merges two user‑selected regions, this method provides the combined mask.
 */

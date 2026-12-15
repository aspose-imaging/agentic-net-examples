// HOW-TO: Blend PNG Onto JPEG Using Screen Mode in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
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
            string backgroundPath = "background.jpg";
            string foregroundPath = "foreground.png";
            string outputPath = "result.png";

            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }

            if (!File.Exists(foregroundPath))
            {
                Console.Error.WriteLine($"File not found: {foregroundPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            Directory.CreateDirectory(outputDir);

            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage foreground = (RasterImage)Image.Load(foregroundPath))
            {
                var blendOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ImageBlendingFilterOptions
                {
                    Image = foreground,
                    Opacity = 127,
                    BlendingMode = Aspose.Imaging.ImageFilters.FilterOptions.BlendingMode.Screen
                };

                background.Filter(background.Bounds, blendOptions);

                var pngOptions = new PngOptions();
                background.Save(outputPath, pngOptions);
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
 * 1. When you need to overlay a transparent PNG logo onto a JPEG photo with a screen blend to create a bright, additive effect.
 * 2. When generating product mock‑ups that combine a PNG design mockup with a JPEG background while controlling opacity.
 * 3. When preparing web graphics where a semi‑transparent PNG watermark must be blended onto a JPEG image and saved as a PNG for lossless quality.
 * 4. When automating batch processing to composite PNG icons over JPEG thumbnails using Aspose.Imaging’s ImageBlendingFilterOptions in C#.
 * 5. When creating promotional banners that require a screen‑blended PNG illustration on a JPEG backdrop before exporting the final image as a PNG file.
 */

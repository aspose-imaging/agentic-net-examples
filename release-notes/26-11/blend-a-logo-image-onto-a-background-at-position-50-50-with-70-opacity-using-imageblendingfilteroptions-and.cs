// HOW-TO: Blend Logo Onto Background Image With Opacity In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string backgroundPath = "background.jpg";
            string logoPath = "logo.png";
            string outputPath = "output/result.png";

            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }

            if (!File.Exists(logoPath))
            {
                Console.Error.WriteLine($"File not found: {logoPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.RasterImage background = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(backgroundPath))
            using (Aspose.Imaging.RasterImage logo = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(logoPath))
            {
                var blendOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ImageBlendingFilterOptions
                {
                    Image = logo,
                    Position = new Aspose.Imaging.Point(50, 50),
                    Opacity = 0.7f
                };

                background.Filter(background.Bounds, blendOptions);

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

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
 * 1. When you need to add a semi‑transparent company logo to product photos for brand consistency before publishing them as PNG files.
 * 2. When creating promotional banners where a watermark logo must appear at a specific offset with 70 % opacity on a JPEG background.
 * 3. When generating dynamic UI assets that overlay an icon onto a background image at runtime using Aspose.Imaging in a C# application.
 * 4. When preparing images for e‑commerce listings that require a logo placed at (50,50) with controlled transparency to avoid obscuring product details.
 * 5. When automating the production of printable graphics where a logo is blended onto a high‑resolution background and saved as lossless PNG.
 */

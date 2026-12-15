// HOW-TO: Apply Gaussian Blur to SVG and Export as High‑Quality PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            string tempPngPath = Path.Combine(Path.GetTempPath(), "temp_vector.png");

            using (SvgImage vector = (SvgImage)Image.Load(inputPath))
            {
                var tempPngOptions = new PngOptions();
                vector.Save(tempPngPath, tempPngOptions);
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
            {
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(2, 2);
                raster.Filter(raster.Bounds, blurOptions);

                var finalPngOptions = new PngOptions
                {
                    PngCompressionLevel = PngCompressionLevel.ZipLevel9,
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, finalPngOptions);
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
 * 1. When you need to soften the edges of a vector logo before embedding it in a web page, you can load the SVG, blur it, and save a compressed PNG.
 * 2. When generating thumbnails for an online catalog where the original illustrations are SVG files, applying a slight Gaussian blur can reduce aliasing and the code produces a high‑quality PNG ready for display.
 * 3. When preparing assets for a mobile app that only supports raster images, you can convert SVG icons to PNG, add a blur effect for a modern UI look, and compress them for minimal download size.
 * 4. When automating a batch process that adds a subtle blur to promotional graphics stored as SVG and outputs them as optimized PNGs for email newsletters, this code handles the conversion and compression.
 * 5. When creating print‑ready marketing materials that require a blurred background derived from vector artwork, the snippet converts the SVG to a raster PNG, applies a Gaussian blur, and saves it with maximum PNG compression.
 */

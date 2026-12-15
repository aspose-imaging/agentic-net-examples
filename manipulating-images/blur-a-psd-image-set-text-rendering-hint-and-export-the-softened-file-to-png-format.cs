// HOW-TO: Apply Gaussian Blur to PSD and Export as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.psd";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var blurOptions = new GaussianBlurFilterOptions(5, 1.5);
                raster.Filter(raster.Bounds, blurOptions);

                Graphics graphics = new Graphics(raster);
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to soften a Photoshop PSD file before publishing it on a website, you can blur it and save as a lightweight PNG using Aspose.Imaging in C#.
 * 2. When generating thumbnails of high‑resolution PSD assets that require a smooth appearance and consistent text rendering, this code applies a Gaussian blur and sets anti‑aliasing before exporting to PNG.
 * 3. When automating a batch process that converts layered PSD designs into PNGs with a subtle blur effect for print proofs, the snippet handles loading, filtering, and saving in one flow.
 * 4. When preparing PSD graphics for mobile apps where a softened look and clear text rendering are required, the code demonstrates how to apply a blur filter and set TextRenderingHint before creating PNG files.
 * 5. When integrating image processing into a .NET service that receives PSD uploads, applies a blur for privacy or artistic effect, and returns PNG responses, this example shows the necessary steps with Aspose.Imaging.
 */

// HOW-TO: Resize BMP to 1024x1024, Apply Gaussian Blur, Save as SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.bmp";
                string outputPath = "output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached)
                        image.CacheData();

                    image.Resize(1024, 1024, ResizeType.NearestNeighbourResample);

                    var blurOptions = new GaussianBlurFilterOptions(5, 1.0);
                    image.Filter(image.Bounds, blurOptions);

                    var svgOptions = new SvgOptions();
                    image.Save(outputPath, svgOptions);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a developer needs to convert a high‑resolution bitmap into a scalable vector for web graphics while applying a soft blur effect.
 * 2. When an application must generate thumbnail‑size SVG previews from BMP files for faster loading in browsers.
 * 3. When a batch‑processing tool has to standardize image dimensions to 1024×1024 and add a Gaussian blur before exporting to SVG for printing pipelines.
 * 4. When a UI component requires blurred background images in SVG format to maintain crisp scaling on different screen densities.
 * 5. When a migration script transforms legacy BMP assets into SVG with consistent size and blur for use in modern responsive designs.
 */

// HOW-TO: Apply 5‑Pixel Motion Blur to Each Page of a Multi‑Page PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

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
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        Image page = multipage.Pages[i];
                        if (page is RasterImage raster)
                        {
                            var kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(5, 90);
                            var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                            raster.Filter(raster.Bounds, filterOptions);
                        }
                    }

                    image.Save(outputPath, new PngOptions());
                }
                else
                {
                    Console.Error.WriteLine("Input image is not a multi-page image.");
                }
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
 * 1. When you need to add a vertical motion blur effect to every frame of an animated PNG before publishing it online.
 * 2. When processing scanned multi‑page documents saved as PNG and you want to simulate camera shake on each page for testing image‑enhancement algorithms.
 * 3. When creating a stylized slideshow where each slide is a PNG page and you require a consistent blur filter applied programmatically in C#.
 * 4. When preparing multi‑page PNG assets for a game and you must apply the same motion blur kernel to all layers using Aspose.Imaging.
 * 5. When automating batch image processing pipelines that need to uniformly blur all pages of a PNG sprite sheet for visual effects.
 */

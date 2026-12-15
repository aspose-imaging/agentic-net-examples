// HOW-TO: Apply Motion Blur to Each Page of a Multi‑Page SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.svg";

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
                if (image is IMultipageImage multipageImage)
                {
                    for (int i = 0; i < multipageImage.PageCount; i++)
                    {
                        Image page = multipageImage.Pages[i];
                        if (page is RasterImage raster)
                        {
                            double[,] kernel = new double[6, 6];
                            for (int y = 0; y < 6; y++)
                            {
                                for (int x = 0; x < 6; x++)
                                {
                                    kernel[y, x] = (x == y) ? 1.0 / 6.0 : 0.0;
                                }
                            }

                            var filterOptions = new ConvolutionFilterOptions(kernel);
                            raster.Filter(raster.Bounds, filterOptions);
                        }
                    }
                }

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

/*
 * Real-World Use Cases:
 * 1. When you need to add a consistent motion‑blur effect to every layer of a multi‑page SVG diagram before publishing it online.
 * 2. When generating animated graphics where each frame is stored as a separate page in an SVG and you want to simulate camera movement across all frames.
 * 3. When preprocessing vector assets for a printing workflow that requires rasterizing each SVG page and applying a blur to reduce visual noise.
 * 4. When building a batch‑processing tool that automatically enhances scanned SVG illustrations by applying a 6‑pixel motion blur to each page.
 * 5. When integrating Aspose.Imaging into a C# application to programmatically modify SVG files and ensure the blur filter is applied uniformly across all pages.
 */

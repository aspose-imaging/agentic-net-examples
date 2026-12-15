// HOW-TO: Apply Gaussian Blur to Each Page of a Multi-Page PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.FileFormats.Tiff.Enums;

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
                if (image is IMultipageImage multipageImage)
                {
                    for (int i = 0; i < multipageImage.PageCount; i++)
                    {
                        Image page = multipageImage.Pages[i];
                        if (page is RasterImage raster)
                        {
                            raster.Filter(raster.Bounds, new GaussianBlurFilterOptions(5, 1.5));
                        }
                    }

                    PngOptions options = new PngOptions
                    {
                        MultiPageOptions = new MultiPageOptions(new IntRange(0, multipageImage.PageCount))
                    };
                    image.Save(outputPath, options);
                }
                else
                {
                    if (image is RasterImage raster)
                    {
                        raster.Filter(raster.Bounds, new GaussianBlurFilterOptions(5, 1.5));
                    }

                    PngOptions options = new PngOptions();
                    image.Save(outputPath, options);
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
 * 1. When you need to soften the appearance of all layers in a multi-page PNG, such as scanned documents, before archiving.
 * 2. When you want to automatically apply a consistent blur effect to each frame of an animated PNG for privacy masking.
 * 3. When processing a multi-page PNG generated from a PDF and you need to reduce noise on every page programmatically.
 * 4. When creating a stylized thumbnail series from a multi-page PNG where each page requires the same Gaussian blur filter.
 * 5. When building a batch image-processing pipeline that must handle both single-page and multi-page PNG files and apply a blur filter uniformly.
 */

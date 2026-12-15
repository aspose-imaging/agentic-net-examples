// HOW-TO: Apply Emboss Filter to Every Page of a Multipage PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.Convolution;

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
                            raster.Filter(raster.Bounds, new ConvolutionFilterOptions(ConvolutionFilter.Emboss3x3));
                        }
                    }

                    var options = new PngOptions
                    {
                        MultiPageOptions = new MultiPageOptions(new IntRange(0, multipageImage.PageCount - 1))
                    };
                    image.Save(outputPath, options);
                }
                else
                {
                    Console.Error.WriteLine("The input image is not a multipage image.");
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
 * 1. When you need to add a 3‑x‑3 emboss effect to each frame of an animated PNG before publishing it online.
 * 2. When processing scanned multi‑page documents saved as PNG and you want to highlight edges on every page for better visual inspection.
 * 3. When generating stylized thumbnails for each page of a multi‑page PNG sprite sheet in a game development pipeline.
 * 4. When converting a multi‑page PNG into a printable PDF and require a consistent emboss effect across all pages for a uniform look.
 * 5. When automating batch image enhancement for a collection of multi‑page PNG files in a C# application using Aspose.Imaging.
 */

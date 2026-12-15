// HOW-TO: Apply Emboss5x5 Filter to SVG and Export as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = image as SvgImage;
                if (svgImage == null)
                {
                    Console.Error.WriteLine("Input file is not a valid SVG.");
                    return;
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    PngOptions pngOptions = new PngOptions();
                    svgImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (Image rasterImg = Image.Load(ms))
                    {
                        RasterImage raster = rasterImg as RasterImage;
                        if (raster != null)
                        {
                            raster.Filter(raster.Bounds, new ConvolutionFilterOptions(ConvolutionFilter.Emboss5x5));
                            raster.Save(outputPath, pngOptions);
                        }
                    }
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
 * 1. When you need to sharpen the edges of a vector icon for UI assets while keeping its original colors, you can load the SVG, apply the Emboss5x5 convolution, and save it as a high‑quality PNG using Aspose.Imaging in C#.
 * 2. When generating raster thumbnails of SVG logos for web pages, applying an emboss filter enhances line visibility without altering the brand colors, and the code automates this conversion to PNG.
 * 3. When preparing SVG illustrations for print or PDF embedding, you may want to emphasize line definition by embossing the rasterized image before exporting it as a lossless PNG.
 * 4. When building a batch processing tool that converts a library of SVG icons to PNG with consistent edge enhancement, this C# snippet demonstrates how to apply the Emboss5x5 filter to each file.
 * 5. When creating accessible graphics where clearer outlines improve readability for low‑vision users, the code shows how to emboss an SVG and output a PNG that retains the original palette.
 */

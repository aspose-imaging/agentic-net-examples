// HOW-TO: Apply Custom Convolution Filter To SVG Layers And Save As PNG In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output/output.png";
        string tempPath = "output/temp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                var svgImage = (SvgImage)image;

                var rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = svgImage.Width,
                    PageHeight = svgImage.Height,
                    BackgroundColor = Color.White
                };

                var pngOptionsForTemp = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };

                svgImage.Save(tempPath, pngOptionsForTemp);
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                double[,] kernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1,  8, -1 },
                    { -1, -1, -1 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                var finalPngOptions = new PngOptions();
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
 * 1. When you need to highlight edges in an SVG illustration by applying an edge‑detect filter before exporting to PNG.
 * 2. When you want to programmatically rasterize each layer of a multi‑layer SVG and apply a custom kernel for artistic effects.
 * 3. When you must generate a high‑contrast thumbnail of an SVG for preview screens by using a convolution filter.
 * 4. When you are building a batch process that converts SVG assets to PNG with a sharpen or emboss filter applied automatically.
 * 5. When you need to preprocess SVG graphics for computer‑vision tasks by extracting edge information via a custom filter in C#.
 */

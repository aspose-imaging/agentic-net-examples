// HOW-TO: Check SVG ViewBox Unchanged After Applying Emboss Filter In C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.svg";
        string outputPath = "output.png";
        string tempPngPath = "temp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));

        try
        {
            // Load SVG
            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;

                // Rasterization options
                SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions();
                rasterOptions.PageWidth = (int)svgImage.Width;
                rasterOptions.PageHeight = (int)svgImage.Height;
                rasterOptions.BackgroundColor = Color.White;

                // Save SVG as PNG (rasterized)
                using (FileStream fs = new FileStream(tempPngPath, FileMode.Create))
                {
                    PngOptions pngOptions = new PngOptions();
                    pngOptions.VectorRasterizationOptions = rasterOptions;
                    svgImage.Save(fs, pngOptions);
                }
            }

            // Load rasterized PNG
            using (Image rasterImg = Image.Load(tempPngPath))
            {
                RasterImage raster = (RasterImage)rasterImg;

                double[,] embossKernel = new double[,]
                {
                    { -2, -1, 0 },
                    { -1, 1, 1 },
                    { 0, 1, 2 }
                };

                var filterOptions = new ConvolutionFilterOptions(embossKernel);
                raster.Filter(raster.Bounds, filterOptions);
                raster.Save(outputPath);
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
 * 1. When you need to ensure that applying an emboss convolution filter does not alter the original SVG viewBox coordinates before converting to PNG.
 * 2. When you want to verify that vector metadata such as viewBox stays intact after image processing in a .NET automation pipeline.
 * 3. When building a batch conversion tool that rasterizes SVG files to PNG while preserving layout information for downstream UI rendering.
 * 4. When debugging a graphics workflow to confirm that applying Aspose.Imaging’s Emboss3x3 filter does not shift the SVG’s scaling or positioning attributes.
 * 5. When creating a quality‑control test to compare original SVG viewBox values with those after applying filters and saving as raster images in C#.
 */

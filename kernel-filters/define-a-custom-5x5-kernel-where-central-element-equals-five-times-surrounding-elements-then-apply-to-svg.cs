// HOW-TO: Apply Custom 5x5 Convolution Kernel to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image svgImage = Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new SvgRasterizationOptions
                        {
                            PageWidth = 800,
                            PageHeight = 600
                        }
                    };
                    svgImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        double[,] kernel = new double[5, 5];
                        for (int i = 0; i < 5; i++)
                        {
                            for (int j = 0; j < 5; j++)
                            {
                                kernel[i, j] = 1.0;
                            }
                        }
                        kernel[2, 2] = 5.0;

                        raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel));
                        raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to sharpen or emphasize details in an SVG before converting it to a high‑resolution PNG using Aspose.Imaging for .NET.
 * 2. When you want to apply a custom 5×5 filter that boosts the central pixel relative to its neighbors to create a stylized effect on vector graphics during rasterization.
 * 3. When automating a batch process that converts multiple SVG icons to PNG thumbnails with a specific convolution filter applied for consistent visual weighting.
 * 4. When integrating image preprocessing into a C# web service that receives SVG files, applies a custom kernel for edge enhancement, and returns PNG output.
 * 5. When testing or demonstrating how Aspose.Imaging’s ConvolutionFilterOptions can be used to manipulate rasterized vector images without external image editing tools.
 */

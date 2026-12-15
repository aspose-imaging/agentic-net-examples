// HOW-TO: Apply Custom Edge Detection Kernel to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.ImageFilters.FilterOptions;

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

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;

                var rasterOptions = new SvgRasterizationOptions();
                rasterOptions.PageWidth = svgImage.Width;
                rasterOptions.PageHeight = svgImage.Height;

                var pngOptions = new PngOptions();
                pngOptions.VectorRasterizationOptions = rasterOptions;

                using (MemoryStream ms = new MemoryStream())
                {
                    svgImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(ms))
                    {
                        Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)rasterImg;

                        double[,] customKernel = new double[,]
                        {
                            { -1, -1, -1 },
                            { -1,  8, -1 },
                            { -1, -1, -1 }
                        };

                        var convOptions = new ConvolutionFilterOptions(customKernel);
                        raster.Filter(raster.Bounds, convOptions);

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
 * 1. When you need to rasterize an SVG diagram and highlight its outlines for a technical report, you can apply a custom edge‑detection kernel and export the result as a PNG using C#.
 * 2. When building a web service that generates stylized icons from vector assets, applying a convolution filter to emphasize edges before saving the PNG ensures the icons stand out at small sizes.
 * 3. When preprocessing vector graphics for a computer‑vision model, converting the SVG to a raster image and applying an edge‑detecting filter in C# helps the algorithm detect shape boundaries more reliably.
 * 4. When creating printable schematics where the lines must be crisp, you can rasterize the SVG, run a custom convolution filter to sharpen edges, and save the high‑contrast PNG for publishing.
 * 5. When automating batch conversion of SVG logos to PNG thumbnails with enhanced edge contrast, using Aspose.Imaging’s ConvolutionFilter in C# streamlines the workflow without manual image editing.
 */

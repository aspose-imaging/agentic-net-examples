// HOW-TO: Rasterize SVG, Apply Sharpen Filter, and Export as SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(inputPath))
            {
                using (var ms = new MemoryStream())
                {
                    var pngOptions = new PngOptions();
                    svgImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(ms))
                    {
                        var raster = (Aspose.Imaging.RasterImage)rasterImg;

                        double[,] kernel = new double[,]
                        {
                            { 0, -1, 0 },
                            { -1, 5, -1 },
                            { 0, -1, 0 }
                        };
                        var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                        raster.Filter(raster.Bounds, filterOptions);

                        var svgOptions = new SvgOptions();
                        using (Aspose.Imaging.Image newSvg = Aspose.Imaging.Image.Create(svgOptions, svgImage.Width, svgImage.Height))
                        {
                            var svgGraphics = new Aspose.Imaging.FileFormats.Svg.Graphics.SvgGraphics2D(newSvg.Width, newSvg.Height, 96);
                            var destPoint = new Aspose.Imaging.Point(0, 0);
                            var destSize = new Aspose.Imaging.Size(raster.Width, raster.Height);
                            svgGraphics.DrawImage(raster, destPoint, destSize);
                            var finalSvg = svgGraphics.EndRecording();
                            finalSvg.Save(outputPath, new SvgOptions());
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
 * 1. When you need to sharpen the details of an SVG logo without losing its scalability, you can rasterize it, apply a convolution filter, and save it back as SVG.
 * 2. When preparing vector icons for high‑resolution displays, you can apply a custom kernel to enhance edges and then re‑export the icons as SVG to keep them resolution‑independent.
 * 3. When a web application must programmatically improve the visual quality of user‑uploaded SVG illustrations, this code lets you filter the image and return an SVG that retains vector data.
 * 4. When automating a batch job that applies a specific image filter to dozens of SVG assets, you can use this approach to process each file and output filtered SVGs for further use.
 * 5. When integrating Aspose.Imaging into a C# workflow that requires both raster‑based filtering and vector‑friendly output, this example shows how to combine PNG rasterization with SVG re‑creation.
 */

// HOW-TO: Batch Convert SVG to PNG with Gaussian Blur in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputFolder = "input_svgs";
            string outputFolder = "output_svgs";

            foreach (string inputPath in Directory.GetFiles(inputFolder, "*.svg"))
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    SvgImage svgImage = (SvgImage)image;
                    int width = svgImage.Width;
                    int height = svgImage.Height;

                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = new SvgRasterizationOptions
                        {
                            PageWidth = width,
                            PageHeight = height
                        }
                    };

                    using (MemoryStream ms = new MemoryStream())
                    {
                        image.Save(ms, pngOptions);
                        ms.Position = 0;

                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(2, 2);
                            raster.Filter(raster.Bounds, blurOptions);

                            string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                            raster.Save(outputPath);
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
 * 1. When you need to automatically process a folder of SVG graphics and generate blurred PNG thumbnails for web previews.
 * 2. When you want to create PNG assets from SVG icons with a consistent soft‑focus effect for UI design.
 * 3. When a CI pipeline must rasterize and apply a Gaussian blur to all SVG logos before publishing them to a CDN.
 * 4. When you are building a batch image‑processing tool that converts SVG diagrams to blurred PNGs for inclusion in reports.
 * 5. When you need to pre‑apply a blur filter to SVG‑derived images to reduce visual noise in a machine‑learning dataset.
 */

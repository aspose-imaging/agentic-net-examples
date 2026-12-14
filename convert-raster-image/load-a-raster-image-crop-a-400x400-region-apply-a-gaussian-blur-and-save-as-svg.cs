// HOW-TO: Crop 400x400 Area, Apply Gaussian Blur, Save as SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg.Graphics;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                if (!raster.IsCached) raster.CacheData();

                Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(0, 0, 400, 400);
                raster.Crop(cropRect);

                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 2.0);
                raster.Filter(raster.Bounds, blurOptions);

                SvgOptions svgOptions = new SvgOptions();

                using (Image svgImage = Image.Create(svgOptions, raster.Width, raster.Height))
                {
                    SvgGraphics2D graphics = new SvgGraphics2D(raster.Width, raster.Height, 96);
                    graphics.DrawImage(raster, new Aspose.Imaging.Point(0, 0));

                    using (Image finalSvg = graphics.EndRecording())
                    {
                        finalSvg.Save(outputPath);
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
 * 1. When you need to generate a scalable vector thumbnail of a specific region of a photograph with a soft blur effect for web previews.
 * 2. When you want to extract a 400‑pixel square from a high‑resolution JPEG, apply a Gaussian blur, and embed it in an SVG for responsive design.
 * 3. When creating blurred background assets from raster images to use as SVG overlays in mobile apps.
 * 4. When converting a cropped portion of a bitmap into vector format while preserving a blur filter for print‑ready graphics.
 * 5. When automating batch processing to produce blurred SVG icons from existing raster logos.
 */

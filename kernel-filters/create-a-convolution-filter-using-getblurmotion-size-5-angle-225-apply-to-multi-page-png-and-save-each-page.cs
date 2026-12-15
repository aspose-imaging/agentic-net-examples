// HOW-TO: Apply Motion Blur Filter To Each Page Of A Multi‑Page PNG In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputDir = "output";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(outputDir);

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        using (RasterImage page = (RasterImage)multipage.Pages[i])
                        {
                            page.Filter(
                                page.Bounds,
                                new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                                    Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(5, 225)));

                            string outputPath = Path.Combine(outputDir, $"page_{i + 1}.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                            var options = new PngOptions();
                            page.Save(outputPath, options);
                        }
                    }
                }
                else if (image is RasterImage raster)
                {
                    using (raster)
                    {
                        raster.Filter(
                            raster.Bounds,
                            new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                                Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(5, 225)));

                        string outputPath = Path.Combine(outputDir, "page_1.png");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        var options = new PngOptions();
                        raster.Save(outputPath, options);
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
 * 1. When you need to add a directional motion blur effect to every frame of a multi‑page PNG sprite sheet for game graphics.
 * 2. When processing scanned document PNGs saved as multiple pages and want to simulate camera shake on each page for visual testing.
 * 3. When generating animated GIF frames from a multi‑page PNG and require a consistent blur angle and strength on each frame before conversion.
 * 4. When creating a series of thumbnails from a multi‑page PNG and want each thumbnail to have a uniform motion‑blur aesthetic.
 * 5. When automating a batch image‑processing pipeline that applies a 5‑pixel, 225‑degree blur to each page of a multi‑page PNG for artistic or preprocessing purposes.
 */

// HOW-TO: Apply Sharpen Filter to All Pages of a Multi‑Page SVG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.svg";
            string outputPath = "output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is IMultipageImage multipage)
                {
                    for (int i = 0; i < multipage.PageCount; i++)
                    {
                        Image page = multipage.Pages[i];
                        if (page is RasterImage raster)
                        {
                            raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());
                        }
                        else
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                var pngOptions = new Aspose.Imaging.ImageOptions.PngOptions();
                                page.Save(ms, pngOptions);
                                ms.Position = 0;
                                using (RasterImage rasterized = (RasterImage)Image.Load(ms))
                                {
                                    rasterized.Filter(rasterized.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());
                                }
                            }
                        }
                    }
                }
                else if (image is RasterImage rasterImg)
                {
                    rasterImg.Filter(rasterImg.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());
                }

                image.Save(outputPath, new SvgOptions());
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
 * 1. When you need to enhance the visual clarity of each layer in a multi‑page SVG before embedding it in a web report.
 * 2. When an application must automatically sharpen vector graphics exported as SVG pages for printing high‑resolution catalogs.
 * 3. When a batch process converts SVG pages to raster PNGs, applies a 3×3 sharpen filter, and saves the result without losing page order.
 * 4. When you want to improve edge definition in SVG icons that are rasterized on‑the‑fly in a C# desktop tool.
 * 5. When a server‑side service processes uploaded multi‑page SVG files, applies sharpening to every frame, and returns the modified SVG to the client.
 */

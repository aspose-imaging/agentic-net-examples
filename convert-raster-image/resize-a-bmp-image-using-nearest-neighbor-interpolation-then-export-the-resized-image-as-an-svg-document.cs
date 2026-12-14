// HOW-TO: Resize BMP Image With Nearest Neighbor And Export To SVG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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
            string inputPath = "input.bmp";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster && !raster.IsCached)
                {
                    raster.CacheData();
                }

                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;
                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                SvgOptions svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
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
 * 1. When you need to double the resolution of a legacy BMP graphic for a web‑based vector illustration and output it as scalable SVG using C#.
 * 2. When converting pixel‑based BMP icons to SVG for high‑DPI displays while preserving sharp edges with nearest‑neighbor interpolation.
 * 3. When processing scanned BMP maps in a batch job and generating SVG files that can be zoomed without loss of detail.
 * 4. When integrating Aspose.Imaging into a .NET application to cache raster data, resize images, and produce SVG assets for responsive UI components.
 * 5. When automating the transformation of BMP assets from a desktop application into SVG format for use in modern HTML5 canvases.
 */

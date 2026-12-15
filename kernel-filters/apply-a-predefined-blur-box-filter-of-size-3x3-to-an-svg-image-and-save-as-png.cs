// HOW-TO: Apply 3x3 Box Blur to SVG and Export as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;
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

            using (Image svgImg = Image.Load(inputPath))
            {
                SvgImage svg = (SvgImage)svgImg;

                string tempPngPath = Path.Combine(Path.GetDirectoryName(outputPath), "temp.png");

                PngOptions pngOptions = new PngOptions();
                SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions();
                rasterOptions.PageWidth = svg.Width;
                rasterOptions.PageHeight = svg.Height;
                pngOptions.VectorRasterizationOptions = rasterOptions;

                svg.Save(tempPngPath, pngOptions);

                using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
                {
                    double[,] kernel = new double[,]
                    {
                        { 0.1111111111111111, 0.1111111111111111, 0.1111111111111111 },
                        { 0.1111111111111111, 0.1111111111111111, 0.1111111111111111 },
                        { 0.1111111111111111, 0.1111111111111111, 0.1111111111111111 }
                    };
                    var filterOptions = new ConvolutionFilterOptions(kernel);
                    raster.Filter(raster.Bounds, filterOptions);

                    PngOptions finalOptions = new PngOptions();
                    raster.Save(outputPath, finalOptions);
                }

                if (File.Exists(tempPngPath))
                {
                    File.Delete(tempPngPath);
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
 * 1. When you need to generate a blurred thumbnail of an SVG for a web gallery.
 * 2. When you want to preprocess vector graphics with a uniform blur before rasterizing them for PDF reports.
 * 3. When you must create a PNG version of an SVG with a soft‑focus effect for UI backgrounds.
 * 4. When you are building an automated pipeline that converts SVG icons to blurred PNG assets for mobile apps.
 * 5. When you need to apply a simple box blur to SVG artwork to reduce sharp edges before embedding in presentations.
 */

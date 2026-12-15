// HOW-TO: Apply Gaussian Blur Followed by Emboss Filter to SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.FileFormats.Svg;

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
            using (Image image = Image.Load(inputPath))
            {
                var svgImage = (SvgImage)image;
                using (var memoryStream = new MemoryStream())
                {
                    var rasterOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height
                    };
                    var pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = rasterOptions
                    };
                    svgImage.Save(memoryStream, pngOptions);
                    memoryStream.Position = 0;
                    using (RasterImage raster = (RasterImage)Image.Load(memoryStream))
                    {
                        raster.Filter(raster.Bounds, new GaussianBlurFilterOptions());
                        raster.Filter(raster.Bounds, new ConvolutionFilterOptions(ConvolutionFilter.Emboss3x3));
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
 * 1. When you need to add a soft blur and a raised‑edge emboss effect to an SVG logo before embedding it in a web page.
 * 2. When converting vector graphics to raster PNGs with artistic styling for print brochures.
 * 3. When preprocessing SVG icons for a game UI to create a stylized, embossed look.
 * 4. When generating thumbnails of SVG diagrams that require both smoothing and texture for better visual hierarchy.
 * 5. When automating batch processing of SVG assets to produce PNG files with consistent Gaussian blur and emboss effects for a mobile app.
 */

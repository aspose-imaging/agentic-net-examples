// HOW-TO: Apply Gaussian Blur to SVG Image and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string tempPngPath = "temp/temp.png";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image svgImage = Image.Load(inputPath))
            {
                var pngOptions = new PngOptions();
                var rasterizationOptions = new SvgRasterizationOptions
                {
                    PageWidth = svgImage.Width,
                    PageHeight = svgImage.Height,
                    BackgroundColor = Color.White
                };
                pngOptions.VectorRasterizationOptions = rasterizationOptions;
                svgImage.Save(tempPngPath, pngOptions);
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
            {
                double[,] gaussianKernel = new double[,]
                {
                    { 0.0625, 0.125,  0.0625 },
                    { 0.125,  0.25,   0.125  },
                    { 0.0625, 0.125,  0.0625 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(gaussianKernel);
                raster.Filter(raster.Bounds, filterOptions);
                raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to convert a vector SVG logo to a raster PNG with a soft blur for web thumbnails.
 * 2. When you want to preprocess SVG illustrations by applying a Gaussian blur before embedding them in a PDF report.
 * 3. When you must generate blurred background images from SVG assets for UI overlays in a WPF application.
 * 4. When you are creating a batch job that rasterizes SVG icons and adds a smoothing filter to reduce aliasing artifacts.
 * 5. When you require an automated way to apply a 3×3 Gaussian kernel to SVG graphics for machine‑learning data augmentation in C#.
 */

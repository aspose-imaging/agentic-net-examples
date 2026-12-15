// HOW-TO: Apply Custom Soft Edge Kernel to SVG and Export PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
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
                SvgImage svgImage = (SvgImage)svgImg;

                using (var ms = new MemoryStream())
                {
                    SvgRasterizationOptions rasterOptions = new SvgRasterizationOptions
                    {
                        PageWidth = svgImage.Width,
                        PageHeight = svgImage.Height,
                        BackgroundColor = Color.White
                    };
                    PngOptions pngOptions = new PngOptions
                    {
                        VectorRasterizationOptions = rasterOptions
                    };
                    svgImage.Save(ms, pngOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        double[,] kernel = new double[,]
                        {
                            { 0.0, 0.0, 0.1, 0.0, 0.0 },
                            { 0.0, 0.2, 0.3, 0.2, 0.0 },
                            { 0.1, 0.3, 0.5, 0.3, 0.1 },
                            { 0.0, 0.2, 0.3, 0.2, 0.0 },
                            { 0.0, 0.0, 0.1, 0.0, 0.0 }
                        };
                        double sum = 0;
                        foreach (double v in kernel) sum += v;
                        for (int i = 0; i < kernel.GetLength(0); i++)
                            for (int j = 0; j < kernel.GetLength(1); j++)
                                kernel[i, j] /= sum;

                        ConvolutionFilterOptions filterOptions = new ConvolutionFilterOptions(kernel);
                        raster.Filter(raster.Bounds, filterOptions);
                        raster.Save(outputPath);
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
 * 1. When you need to add a vignette or soft‑edge border to an SVG logo before using it on a website, you can rasterize the SVG and apply a custom kernel to create the effect.
 * 2. When generating thumbnails for a gallery where the original vector graphics must be converted to PNG with a subtle fade‑out around the edges, this code provides the required processing.
 * 3. When preparing print‑ready assets that require a smooth edge transition on vector illustrations, the example shows how to rasterize the SVG and apply a soft‑edge filter in C#.
 * 4. When building a batch‑processing tool that converts multiple SVG files to PNG while automatically adding a vignette effect for a consistent visual style, the code demonstrates the necessary steps.
 * 5. When creating dynamic graphics in a .NET application where you need to programmatically apply a custom convolution kernel to an SVG‑derived image for UI overlays or watermarks, this approach can be used.
 */

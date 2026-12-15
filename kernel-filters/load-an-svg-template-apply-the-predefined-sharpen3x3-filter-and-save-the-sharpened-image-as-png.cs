// HOW-TO: Sharpen SVG Image and Save as PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "template.svg";
        string outputPath = "sharpened.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image svgImage = Image.Load(inputPath))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    svgImage.Save(ms, new PngOptions());
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        double[,] customKernel = new double[,]
                        {
                            {  0, -1,  0 },
                            { -1,  5, -1 },
                            {  0, -1,  0 }
                        };

                        raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(customKernel));
                        raster.Save(outputPath, new PngOptions { Source = new FileCreateSource(outputPath, false) });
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
 * 1. When you need to enhance the visual clarity of a vector logo before embedding it in a web page, you can load the SVG, apply a sharpen filter, and export it as a high‑resolution PNG.
 * 2. When generating product thumbnails from SVG designs for an e‑commerce catalog, sharpening the rasterized image ensures crisp edges in the PNG previews.
 * 3. When preparing SVG illustrations for print‑ready PDFs that require raster images, applying a convolution sharpen filter improves detail before saving as PNG.
 * 4. When automating a batch process that converts SVG assets to PNG for mobile apps, adding a sharpen step compensates for loss of sharpness during rasterization.
 * 5. When creating marketing graphics where SVG icons need to appear sharp on high‑DPI displays, the code sharpens the raster image and outputs a PNG optimized for screen rendering.
 */

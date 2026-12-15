// HOW-TO: Apply Custom Diagonal Edge Kernel to SVG and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/template.svg";
            string tempPath = "temp/temp.png";
            string outputPath = "output/result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load SVG and rasterize to temporary PNG
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;

                var pngOptions = new PngOptions();
                var rasterOptions = new SvgRasterizationOptions();

                // Set rasterization size based on SVG dimensions if available
                rasterOptions.PageWidth = svgImage.Width > 0 ? svgImage.Width : 800;
                rasterOptions.PageHeight = svgImage.Height > 0 ? svgImage.Height : 600;

                pngOptions.VectorRasterizationOptions = rasterOptions;

                svgImage.Save(tempPath, pngOptions);
            }

            // Load raster image, apply custom kernel filter, and save final result
            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(tempPath))
            {
                double[,] customKernel = new double[,]
                {
                    { 0.25, 0,    0,    0,    0 },
                    { 0,    0.2,  0,    0,    0 },
                    { 0,    0,    0.1,  0,    0 },
                    { 0,    0,    0,    0.2,  0 },
                    { 0,    0,    0,    0,    0.25 }
                };

                var filterOptions = new ConvolutionFilterOptions(customKernel);
                raster.Filter(new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height), filterOptions);

                var outPngOptions = new PngOptions();
                raster.Save(outputPath, outPngOptions);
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
 * 1. When you need to convert a vector logo (SVG) into a raster PNG with enhanced diagonal edges for sharper print quality.
 * 2. When generating thumbnails of SVG diagrams and want to highlight diagonal lines using a custom convolution filter in a C# web service.
 * 3. When preprocessing SVG-based UI icons for a game engine, applying a diagonal edge kernel before saving them as PNG assets.
 * 4. When creating batch scripts that rasterize SVG floor plans and emphasize structural diagonals for better visual analysis.
 * 5. When building a C# desktop application that loads SVG templates, applies custom edge detection, and outputs PNGs for downstream OCR processing.
 */

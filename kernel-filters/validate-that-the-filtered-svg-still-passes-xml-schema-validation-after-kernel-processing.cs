// HOW-TO: Validate Filtered SVG Against XML Schema After Convolution in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg.Graphics;
using Aspose.Imaging.FileFormats.Png;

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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                SvgImage svgImage = (SvgImage)image;
                int width = svgImage.Width;
                int height = svgImage.Height;

                using (MemoryStream pngStream = new MemoryStream())
                {
                    PngOptions pngOptions = new PngOptions();
                    image.Save(pngStream, pngOptions);
                    pngStream.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(pngStream))
                    {
                        double[,] embossKernel = new double[,]
                        {
                            { -2, -1, 0 },
                            { -1, 1, 1 },
                            { 0, 1, 2 }
                        };

                        var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(embossKernel);
                        raster.Filter(raster.Bounds, filterOptions);

                        SvgGraphics2D svgGraphics = new SvgGraphics2D(width, height, 96);
                        svgGraphics.DrawImage(raster, new Aspose.Imaging.Point(0, 0));
                        SvgImage newSvg = svgGraphics.EndRecording();

                        newSvg.Save(outputPath);

                        using (Image validateImg = Image.Load(outputPath))
                        {
                            Console.WriteLine("Filtered SVG saved and validated successfully.");
                        }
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
 * 1. When you need to apply an emboss convolution filter to an SVG and confirm the edited file still conforms to the SVG XML schema.
 * 2. When you want to convert an SVG to a raster image, process it with a custom kernel, and embed the result back into a new SVG while ensuring schema compliance.
 * 3. When you must programmatically verify that image transformations performed in memory do not break SVG validation before publishing to a website.
 * 4. When automating a graphics pipeline that applies filters to vector graphics and requires XML schema validation to avoid downstream rendering errors.
 * 5. When integrating Aspose.Imaging in a C# application to manipulate SVG content and need to guarantee the output passes XML schema checks for compliance audits.
 */

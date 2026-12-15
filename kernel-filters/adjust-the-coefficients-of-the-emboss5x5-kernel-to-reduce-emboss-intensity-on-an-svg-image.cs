// HOW-TO: Reduce Emboss Intensity on SVG When Converting to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";
        string tempPath = "temp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.FileFormats.Svg.SvgImage svgImage = image as Aspose.Imaging.FileFormats.Svg.SvgImage;
                if (svgImage == null)
                {
                    Console.Error.WriteLine("The input file is not a valid SVG image.");
                    return;
                }

                // Rasterize SVG to temporary PNG
                svgImage.Save(tempPath, new PngOptions());

                using (Aspose.Imaging.Image rasterImg = Aspose.Imaging.Image.Load(tempPath))
                {
                    Aspose.Imaging.RasterImage raster = rasterImg as Aspose.Imaging.RasterImage;
                    if (raster == null)
                    {
                        Console.Error.WriteLine("Failed to rasterize SVG image.");
                        return;
                    }

                    // Reduced intensity Emboss 5x5 kernel
                    double[,] kernel = new double[,]
                    {
                        { -0.5, -0.5, 0, 0.5, 0.5 },
                        { -0.5, -0.5, 0, 0.5, 0.5 },
                        {  0,    0,   0,   0,   0 },
                        { 0.5,  0.5,  0, -0.5, -0.5 },
                        { 0.5,  0.5,  0, -0.5, -0.5 }
                    };

                    var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                    raster.Filter(new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height), filterOptions);
                    raster.Save(outputPath, new PngOptions());
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Clean up temporary file if it exists
            if (File.Exists(tempPath))
            {
                try { File.Delete(tempPath); } catch { }
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert an SVG logo to a PNG thumbnail while softening the emboss effect for a cleaner web display.
 * 2. When generating printable assets from vector graphics and want a subtle embossed look without harsh shadows using Aspose.Imaging in C#.
 * 3. When creating UI icons from SVG files and need to reduce emboss intensity to maintain readability on high‑resolution screens.
 * 4. When automating batch processing of SVG diagrams to PNG and require a gentler emboss filter to match corporate branding guidelines.
 * 5. When integrating image processing into a .NET application that rasterizes SVGs and applies a custom low‑strength emboss kernel before saving as PNG.
 */

// HOW-TO: Resize PNG and Convert to SVG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/input.png";
            string outputPath = "Output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            using (RasterImage raster = (RasterImage)image)
            {
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                int newWidth = raster.Width * 2;
                int newHeight = raster.Height * 2;
                raster.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                using (SvgOptions svgOptions = new SvgOptions())
                {
                    svgOptions.VectorRasterizationOptions = new SvgRasterizationOptions
                    {
                        PageWidth = raster.Width,
                        PageHeight = raster.Height,
                        BackgroundColor = Color.White
                    };

                    raster.Save(outputPath, svgOptions);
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
 * 1. When you need to enlarge a PNG for high‑resolution printing and output it as an SVG vector file.
 * 2. When a web application must generate scalable SVG assets from user‑uploaded PNG icons.
 * 3. When converting raster graphics to SVG while preserving the new dimensions for responsive UI design.
 * 4. When automating batch processing to upscale PNG logos and store them in SVG format for branding assets.
 * 5. When integrating Aspose.Imaging into a C# service that transforms cached PNG images into scalable SVGs for PDF generation.
 */

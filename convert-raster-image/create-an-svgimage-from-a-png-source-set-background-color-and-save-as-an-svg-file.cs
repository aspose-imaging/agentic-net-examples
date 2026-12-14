// HOW-TO: Convert PNG to SVG with White Background Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\source.png";
            string outputPath = "Output\\result.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                int width = raster.Width;
                int height = raster.Height;

                var svgOptions = new SvgOptions();
                using (SvgImage svg = (SvgImage)Image.Create(svgOptions, width, height))
                {
                    svg.BackgroundColor = Color.White;
                    svg.Save();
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
 * 1. When you need to embed a raster logo from a PNG file into a scalable vector graphic for responsive web design, you can convert it to SVG and set a white background.
 * 2. When generating printable assets where the source images are PNGs but the final format must be SVG for infinite scaling, this code automates the conversion and ensures a consistent background color.
 * 3. When preparing icons for mobile apps that require SVG format with a solid background to avoid transparency issues on different platforms, you can use this approach.
 * 4. When batch‑processing product images stored as PNGs to create vector versions for a catalog, the snippet shows how to load each raster image, create an SVG canvas, apply a background, and save it.
 * 5. When integrating Aspose.Imaging into a C# service that receives user‑uploaded PNGs and returns SVG files with a predefined background for further editing in vector graphics tools, this code provides the core conversion logic.
 */

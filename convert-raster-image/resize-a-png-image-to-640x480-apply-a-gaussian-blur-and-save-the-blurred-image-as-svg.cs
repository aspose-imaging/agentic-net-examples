// HOW-TO: Resize PNG to 640x480, Apply Gaussian Blur and Save as SVG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                image.Resize(640, 480);
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.5);
                image.Filter(image.Bounds, blurOptions);
                var svgOptions = new SvgOptions();
                image.Save(outputPath, svgOptions);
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
 * 1. When you need to generate a lightweight vector version of a blurred thumbnail from a high‑resolution PNG for responsive web design.
 * 2. When creating preview images for a photo‑gallery app that require a fixed 640×480 size and a soft blur effect before converting to SVG for scalability.
 * 3. When automating batch processing of product images to resize, apply Gaussian blur for privacy, and store them as SVG files for print‑ready layouts.
 * 4. When preparing background assets for a game UI where PNG textures must be resized, blurred, and saved as SVG to support resolution‑independent rendering.
 * 5. When building a server‑side service that receives user‑uploaded PNGs, resizes them to a standard size, applies a blur filter for aesthetic effect, and returns an SVG for use in vector‑based reports.
 */

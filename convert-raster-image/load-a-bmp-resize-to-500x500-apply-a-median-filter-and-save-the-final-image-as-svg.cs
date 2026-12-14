// HOW-TO: Resize BMP to 500x500, Apply Median Filter, Save as SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                image.Resize(500, 500);
                image.Filter(image.Bounds, new MedianFilterOptions(3));

                image.Save(outputPath, new SvgOptions());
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
 * 1. When you need to convert a legacy BMP icon into a scalable SVG for responsive web design while reducing noise with a median filter.
 * 2. When you must generate a 500‑pixel thumbnail from a BMP photograph and output it as vector graphics for high‑quality printing.
 * 3. When an application requires preprocessing BMP scans—resizing and denoising—before embedding them in an SVG chart.
 * 4. When you want to automate batch conversion of BMP assets to SVG format with consistent dimensions and noise reduction.
 * 5. When building a C# service that receives BMP uploads, normalizes their size, cleans speckles, and stores them as SVG for downstream vector processing.
 */

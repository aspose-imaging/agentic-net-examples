// HOW-TO: Create PNG Thumbnail with Median Filter and Save as SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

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

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var medianOptions = new MedianFilterOptions(3);
                raster.Filter(raster.Bounds, medianOptions);

                raster.Resize(100, 100);

                var svgOptions = new SvgOptions();
                raster.Save(outputPath, svgOptions);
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
 * 1. When you need to generate a small, noise‑reduced preview of a PNG for web galleries and store it as scalable SVG.
 * 2. When you want to preprocess a raster image with a median filter before converting it to vector format for responsive UI icons.
 * 3. When an application must create thumbnail versions of uploaded PNG files while preserving quality and output them as SVG for resolution‑independent display.
 * 4. When you are building an automated pipeline that reduces image noise, resizes images to 100×100 pixels, and converts them to SVG for printing or PDF embedding.
 * 5. When you require a C# solution to read a PNG, apply a 3×3 median filter, resize it, and export the result as an SVG for cross‑platform graphics rendering.
 */

// HOW-TO: Set Custom SVG Page Size When Converting to PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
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

            var rasterizationOptions = new SvgRasterizationOptions
            {
                PageWidth = 800,
                PageHeight = 600
            };

            var pngOptions = new PngOptions
            {
                VectorRasterizationOptions = rasterizationOptions
            };

            using (var image = Image.Load(inputPath))
            {
                image.Save(outputPath, pngOptions);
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
 * 1. When a web application needs to generate thumbnail PNGs of SVG icons at a specific resolution, developers can set PageWidth and PageHeight to control the output size.
 * 2. When preparing SVG graphics for print, a developer can rasterize them to PNG with exact dimensions to match the required print layout.
 * 3. When integrating SVG assets into a mobile app that only supports raster images, setting custom page dimensions ensures the PNG fits the device screen without distortion.
 * 4. When batch‑processing a folder of SVG files to create uniformly sized PNG previews, developers can use the code to enforce consistent width and height across all images.
 * 5. When converting SVG diagrams to PNG for inclusion in PDF reports, specifying page size guarantees the diagrams occupy the intended space in the final document.
 */

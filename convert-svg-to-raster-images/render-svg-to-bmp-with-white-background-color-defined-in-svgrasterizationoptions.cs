// HOW-TO: Render SVG to BMP with White Background Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                var rasterizationOptions = new SvgRasterizationOptions
                {
                    BackgroundColor = Color.White
                };

                var bmpOptions = new BmpOptions
                {
                    VectorRasterizationOptions = rasterizationOptions
                };

                image.Save(outputPath, bmpOptions);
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
 * 1. When you need to convert vector graphics from an SVG file into a BMP image for legacy Windows applications while ensuring a solid white background.
 * 2. When generating thumbnail previews of SVG icons for a desktop software that only supports BMP format and requires a consistent background color.
 * 3. When automating a batch process that transforms SVG logos into BMP assets for printing on devices that cannot handle transparency.
 * 4. When creating BMP resources from SVG diagrams for a game engine that expects raster images with a predefined background.
 * 5. When exporting SVG charts to BMP for inclusion in PDF reports where the PDF generator does not support SVG and a white canvas is required.
 */

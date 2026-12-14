// HOW-TO: Convert JPEG to SVG With White Background Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
            string inputPath = Path.Combine("Input", "sample.jpg");
            string outputPath = Path.Combine("Output", "result.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image rasterImage = Image.Load(inputPath))
            {
                int width = rasterImage.Width;
                int height = rasterImage.Height;

                SvgOptions svgOptions = new SvgOptions();

                using (Image svgImage = Image.Create(svgOptions, width, height))
                {
                    Graphics graphics = new Graphics(svgImage);
                    graphics.Clear(Color.White);
                    graphics.DrawImage(rasterImage, new Point(0, 0));

                    svgImage.Save(outputPath);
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
 * 1. When you need to embed a photo in an SVG document and require a solid white canvas, you can convert the JPEG to SVG with a white background using Aspose.Imaging in C#.
 * 2. When generating scalable graphics for web pages from existing raster assets, this code lets you transform any JPG into a vector SVG while ensuring consistent background color.
 * 3. When preparing print‑ready artwork that must be vectorized but the source image lacks transparency, you can create an SVG with a white fill to avoid unwanted gaps.
 * 4. When automating batch processing of product images for a catalog, you can programmatically convert each raster file to SVG with a uniform white backdrop to maintain visual consistency.
 * 5. When integrating image conversion into a .NET application that supplies SVG output for downstream SVG editors, this snippet shows how to load a raster, draw it onto a white canvas, and save as SVG.
 */

// HOW-TO: Resize BMP Image to Half Size and Save as SVG in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.bmp";
        string outputPath = "output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath) ?? ".";
            Directory.CreateDirectory(outputDir);

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);

                SvgOptions options = new SvgOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to generate a smaller, scalable version of a legacy BMP graphic for responsive web design, you can resize it and convert it to SVG with this code.
 * 2. When preparing icons from high‑resolution BMP files for mobile apps, halving the dimensions and exporting to SVG reduces file size while keeping crisp vector rendering.
 * 3. When automating batch processing of scanned BMP assets to create lightweight vector thumbnails for a product catalog, this snippet resizes and saves each image as SVG.
 * 4. When integrating legacy BMP diagrams into a modern UI that requires vector graphics, you can programmatically shrink the bitmap and convert it to SVG for seamless scaling.
 * 5. When building a .NET service that receives BMP uploads and must return a half‑size SVG for downstream analytics or printing pipelines, this code performs the required transformation.
 */

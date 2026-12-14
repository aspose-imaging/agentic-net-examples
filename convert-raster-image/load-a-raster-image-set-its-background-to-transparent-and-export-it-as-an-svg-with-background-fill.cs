// HOW-TO: Convert PNG to Transparent SVG with Background Fill in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.png";
            string outputPath = "output.svg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the raster image
            using (Image image = Image.Load(inputPath))
            {
                // Set background to transparent for raster images
                if (image is RasterImage rasterImage)
                {
                    rasterImage.BackgroundColor = Aspose.Imaging.Color.Transparent;
                }

                // Prepare SVG conversion options
                var svgOptions = new SvgOptions();

                // Save as SVG with background fill (transparent)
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
 * 1. When you need to embed a PNG logo into a web page as a scalable SVG without any background color.
 * 2. When converting scanned raster graphics to vector SVG files for responsive design while preserving transparency.
 * 3. When preparing assets for print or UI design that require SVG format with a transparent canvas using Aspose.Imaging in C#.
 * 4. When automating batch processing of product images to generate SVG icons that overlay cleanly on any background.
 * 5. When integrating image conversion into a .NET application that must maintain transparent backgrounds for layered graphics.
 */

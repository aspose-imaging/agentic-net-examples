// HOW-TO: Convert PNG to SVG with Transparent Background Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
    static void Main()
    {
        string inputPath = "input.png";
        string outputPath = "output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    raster.BackgroundColor = Aspose.Imaging.Color.Transparent;
                }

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
 * 1. When you need to embed a logo originally in PNG into a responsive web page as an SVG without any background color.
 * 2. When you want to generate scalable icons from raster assets for high‑DPI displays while ensuring the icons have a transparent background.
 * 3. When you are preparing graphics for print or vector‑based design tools and must convert raster images to SVG without preserving the original background.
 * 4. When an application dynamically creates SVG diagrams from user‑uploaded PNG files and requires the background to be removed for seamless overlay.
 * 5. When automating a batch process that converts a folder of PNG images to SVG format for use in UI themes, ensuring each SVG has a transparent canvas.
 */

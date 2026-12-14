// HOW-TO: Convert SVG to PNG with Transparent Background in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var rasterOptions = new SvgRasterizationOptions
                {
                    BackgroundColor = Color.Transparent,
                    PageWidth = image.Width,
                    PageHeight = image.Height
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions
                };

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
 * 1. When you need to embed an SVG logo into a web page that only supports PNG images while preserving its transparent background using Aspose.Imaging for .NET.
 * 2. When generating thumbnails for vector graphics in a desktop C# application and you want the thumbnails to retain transparency for overlay effects.
 * 3. When exporting SVG diagrams from a reporting tool to PNG files for inclusion in PDF reports that require a clear background, leveraging Aspose.Imaging's rasterization options.
 * 4. When creating assets for mobile apps where the design files are in SVG but the platform only accepts PNG with an alpha channel, and you automate the conversion in C#.
 * 5. When automating a batch conversion of SVG icons to PNG for a UI library, ensuring the icons remain transparent for theme customization using Aspose.Imaging.
 */

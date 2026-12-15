// HOW-TO: Render SVG to PNG with Specific Inch Dimensions in C# (Aspose.Imaging for .NET)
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
            string inputPath = "Input\\sample.svg";
            string outputPath = "Output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                float inchesWidth = 5.0f;
                float inchesHeight = 3.0f;
                float dpi = 96.0f;

                var rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = inchesWidth * dpi,
                    PageHeight = inchesHeight * dpi,
                    BackgroundColor = Color.White
                };

                var pngOptions = new PngOptions
                {
                    VectorRasterizationOptions = rasterOptions,
                    ResolutionSettings = new ResolutionSetting(dpi, dpi)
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
 * 1. When you need to generate a PNG thumbnail of an SVG logo that fits exactly a 5-by-3-inch print area at 96 dpi.
 * 2. When a web service must convert user-uploaded SVG diagrams into fixed-size PNG images for PDF reports.
 * 3. When a desktop application requires consistent physical dimensions for SVG icons before embedding them in a Word document.
 * 4. When an automated build pipeline creates marketing assets and must ensure each PNG matches the specified inch dimensions for print specifications.
 * 5. When you want to control the raster output size of an SVG chart in C# to match a predefined layout in a PowerPoint slide.
 */

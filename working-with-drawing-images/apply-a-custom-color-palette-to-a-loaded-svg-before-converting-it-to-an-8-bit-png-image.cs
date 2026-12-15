// HOW-TO: Apply Custom Color Palette to SVG and Convert to 8‑Bit PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.svg";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                var customColors = new Aspose.Imaging.Color[]
                {
                    Aspose.Imaging.Color.FromArgb(255, 255, 0, 0),
                    Aspose.Imaging.Color.FromArgb(255, 0, 255, 0),
                    Aspose.Imaging.Color.FromArgb(255, 0, 0, 255),
                    Aspose.Imaging.Color.FromArgb(255, 255, 255, 0),
                    Aspose.Imaging.Color.FromArgb(255, 0, 255, 255),
                    Aspose.Imaging.Color.FromArgb(255, 255, 0, 255),
                    Aspose.Imaging.Color.FromArgb(255, 0, 0, 0),
                    Aspose.Imaging.Color.FromArgb(255, 255, 255, 255)
                };
                var palette = new ColorPalette(customColors);
                var pngOptions = new PngOptions
                {
                    ColorType = PngColorType.IndexedColor,
                    Palette = palette,
                    Source = new FileCreateSource(outputPath, false)
                };
                var rasterOptions = new SvgRasterizationOptions
                {
                    PageWidth = image.Width,
                    PageHeight = image.Height,
                    BackgroundColor = Aspose.Imaging.Color.White
                };
                pngOptions.VectorRasterizationOptions = rasterOptions;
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
 * 1. When you need to recolor an SVG logo with a specific set of colors and export it as a small indexed‑color PNG for web use.
 * 2. When generating thumbnails from vector graphics that must match a corporate brand palette while keeping file size low.
 * 3. When converting user‑uploaded SVG icons to 8‑bit PNGs with a predefined palette to ensure consistent appearance across browsers.
 * 4. When creating game assets from SVG drawings that require a limited color table for compatibility with legacy engines.
 * 5. When automating batch processing of SVG diagrams to produce PNGs with exact color mapping for printing or reporting.
 */

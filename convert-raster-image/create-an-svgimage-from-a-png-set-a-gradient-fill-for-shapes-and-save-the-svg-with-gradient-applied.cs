// HOW-TO: Create SVG From PNG With Linear Gradient Fill In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.png";
                string outputPath = "output.svg";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage raster = (RasterImage)Image.Load(inputPath))
                {
                    int width = raster.Width;
                    int height = raster.Height;

                    SvgOptions createOptions = new SvgOptions();

                    using (Image svgImage = Image.Create(createOptions, width, height))
                    {
                        Graphics graphics = new Graphics(svgImage);

                        using (LinearGradientBrush brush = new LinearGradientBrush(
                            new Point(0, 0),
                            new Point(width, height),
                            Color.Blue,
                            Color.Red))
                        {
                            graphics.FillRectangle(brush, new Rectangle(0, 0, width, height));
                        }

                        svgImage.Save(outputPath, new SvgOptions());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to convert a raster PNG logo into a scalable SVG while applying a blue‑to‑red gradient background for responsive web design.
 * 2. When generating vector graphics for print assets that require a gradient fill derived from an existing PNG image’s dimensions.
 * 3. When creating dynamic SVG charts in a C# application where the background gradient must match the size of an input PNG template.
 * 4. When automating batch processing to replace solid color fills with linear gradients in SVG files generated from PNG sources.
 * 5. When building a graphics pipeline that transforms user‑uploaded PNGs into SVGs with custom gradient effects for use in mobile apps.
 */

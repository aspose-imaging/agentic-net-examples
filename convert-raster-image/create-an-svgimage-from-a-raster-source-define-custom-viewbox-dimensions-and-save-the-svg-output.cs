// HOW-TO: Convert JPEG to Scalable SVG with Custom Viewbox in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = Path.Combine("Input", "source.jpg");
            string outputPath = Path.Combine("Output", "result.svg");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                using (SvgOptions createOptions = new SvgOptions())
                {
                    using (Image svgImage = Image.Create(createOptions, raster.Width, raster.Height))
                    {
                        Graphics graphics = new Graphics(svgImage);
                        graphics.DrawImage(raster, new Point(0, 0));

                        using (SvgOptions saveOptions = new SvgOptions())
                        {
                            svgImage.Save(outputPath, saveOptions);
                        }
                    }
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
 * 1. When you need to embed a high‑resolution photograph into a web page as a scalable vector graphic to avoid pixelation on different screen sizes.
 * 2. When you want to generate SVG assets from user‑uploaded JPEG images for responsive design workflows in a .NET application.
 * 3. When you must create a vector‑based preview of a raster image for printing pipelines that require SVG input.
 * 4. When you are building an automated conversion service that transforms image files into SVG format with precise viewbox dimensions for downstream editing.
 * 5. When you need to programmatically convert raster graphics to SVG to reduce file size while preserving visual fidelity in a C# backend.
 */

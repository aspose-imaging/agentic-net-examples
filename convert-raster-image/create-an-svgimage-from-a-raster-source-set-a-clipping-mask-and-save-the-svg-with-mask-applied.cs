// HOW-TO: Convert JPEG to SVG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Svg.Graphics;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\source.jpg";
            string outputPath = "Output\\result.svg";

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

                var svgGraphics = new SvgGraphics2D(width, height, 96);
                svgGraphics.DrawImage(raster, new Aspose.Imaging.Point(0, 0));

                SvgImage svgImage = svgGraphics.EndRecording();
                svgImage.Save(outputPath);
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
 * 1. When you need to embed a photographic JPEG into an SVG for scalable web graphics while preserving the original bitmap.
 * 2. When you want to generate vector‑based reports that include raster images without manually converting each file.
 * 3. When an application must programmatically create SVG assets from user‑uploaded photos for responsive design.
 * 4. When you need to automate batch conversion of a folder of raster pictures to SVG format in a .NET service.
 * 5. When you are building a graphics pipeline that combines raster and vector elements and requires saving the final composition as an SVG file.
 */

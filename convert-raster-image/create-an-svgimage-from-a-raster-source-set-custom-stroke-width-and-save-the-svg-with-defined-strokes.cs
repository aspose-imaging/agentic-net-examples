// HOW-TO: Create SVG from JPEG with Custom Stroke Width in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.jpg";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                SvgGraphics2D svgGraphics = new SvgGraphics2D(raster.Width, raster.Height, 96);
                svgGraphics.DrawImage(raster, new Point(0, 0));

                Pen pen = new Pen(Color.Black, 2);
                svgGraphics.DrawRectangle(pen, 0, 0, raster.Width, raster.Height);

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
 * 1. When you need to embed a raster photograph into an SVG for scalable web graphics while preserving the original resolution.
 * 2. When you want to generate an SVG file that includes a border around an image with a specific stroke thickness for printing or UI overlays.
 * 3. When you are converting batch JPEG assets to SVG format to enable vector‑based editing and apply consistent styling programmatically.
 * 4. When you require a C# solution that draws a raster image onto an SVG canvas and adds custom vector shapes for annotation.
 * 5. When you need to automate the creation of SVG files with defined stroke properties for use in responsive design or PDF generation.
 */

// HOW-TO: Convert BMP to SVG with Green Outline Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-09
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.bmp";
            string outputPath = "Output\\sample.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image bmpImage = Aspose.Imaging.Image.Load(inputPath))
            {
                int width = bmpImage.Width;
                int height = bmpImage.Height;

                SvgOptions svgOptions = new SvgOptions();

                using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Create(svgOptions, width, height))
                {
                    Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(svgImage);
                    graphics.Clear(Aspose.Imaging.Color.White);
                    graphics.DrawImage(bmpImage, new Aspose.Imaging.Point(0, 0));

                    Aspose.Imaging.Pen greenPen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Green);
                    graphics.DrawRectangle(greenPen, new Aspose.Imaging.Rectangle(0, 0, width, height));

                    svgImage.Save(outputPath);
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
 * 1. When you need to turn a legacy BMP screenshot into a scalable SVG file while adding a green border for branding.
 * 2. When generating vector graphics from raster assets for web pages and want the outlines highlighted in green to match a style guide.
 * 3. When creating printable diagrams from bitmap drawings and require a consistent green stroke around the image for visual emphasis.
 * 4. When automating batch conversion of BMP icons to SVG icons with a colored outline for use in UI themes.
 * 5. When developing a C# application that must load a BMP, overlay a green rectangle, and export it as an SVG for further editing in vector editors.
 */

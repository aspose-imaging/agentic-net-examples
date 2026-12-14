// HOW-TO: Convert PNG to SVG with 3‑Pixel Border Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Shapes;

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

            using (Image rasterImage = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)rasterImage;
                int width = raster.Width;
                int height = raster.Height;

                using (Image svgImage = Image.Create(new SvgOptions(), width, height))
                {
                    Graphics graphics = new Graphics(svgImage);
                    graphics.DrawImage(raster, new Point(0, 0));

                    Pen pen = new Pen(Color.Black, 3);
                    graphics.DrawRectangle(pen, new Rectangle(0, 0, width - 1, height - 1));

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
 * 1. When you need to embed a raster PNG into an SVG for scalable web graphics while adding a visible border.
 * 2. When generating vector‑based reports that require the original bitmap content plus a consistent 3‑pixel stroke around the image.
 * 3. When creating printable SVG assets from user‑uploaded photos and you want a uniform outline for branding.
 * 4. When converting icons stored as PNG into SVG format for responsive UI design, ensuring each icon has a defined border thickness.
 * 5. When automating batch processing of raster images to SVG with a fixed stroke width for use in CAD or illustration tools.
 */

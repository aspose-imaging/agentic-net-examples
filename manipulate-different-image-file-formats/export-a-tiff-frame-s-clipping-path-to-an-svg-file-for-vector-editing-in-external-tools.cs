// HOW-TO: Export TIFF Clipping Path to SVG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.PathResources;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input/sample.tif";
            string outputPath = "Output/clipPath.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image tiffImage = Image.Load(inputPath))
            {
                TiffImage tiff = (TiffImage)tiffImage;

                var pathResources = tiff.ActiveFrame.PathResources;
                if (pathResources == null || pathResources.Count == 0)
                {
                    Console.Error.WriteLine("No clipping path found in the TIFF frame.");
                    return;
                }

                GraphicsPath graphicsPath = PathResourceConverter.ToGraphicsPath(
                    pathResources.ToArray(),
                    tiff.ActiveFrame.Size);

                using (Image svgImage = Image.Create(
                    new SvgOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    },
                    tiff.Width,
                    tiff.Height))
                {
                    SvgImage svg = (SvgImage)svgImage;
                    Graphics graphics = new Graphics(svg);
                    Pen pen = new Pen(Color.Black);
                    graphics.DrawPath(pen, graphicsPath);
                    svg.Save();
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
 * 1. When you need to extract a vector clipping mask from a multi‑page TIFF and edit it in a design tool such as Adobe Illustrator, you can export the path to an SVG file.
 * 2. When a publishing workflow requires converting raster‑based TIFF cut‑outs into scalable SVG assets for responsive web layouts, this code automates the conversion.
 * 3. When a digital archiving system must preserve the original clipping information of scanned documents and make it searchable as vector data, you can save the path as SVG.
 * 4. When a graphics application needs to reuse a TIFF’s embedded clipping path as a vector shape for further drawing or animation in a C# project, the code provides the necessary export.
 * 5. When you are building a batch‑processing tool that extracts and validates clipping paths from thousands of TIFF files before sending them to a vector‑editing pipeline, this snippet handles the extraction and SVG creation.
 */

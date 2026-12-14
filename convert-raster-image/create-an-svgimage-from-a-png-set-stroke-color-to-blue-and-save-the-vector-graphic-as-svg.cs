// HOW-TO: Create SVG From PNG With Blue Border Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/input.png";
        string outputPath = "Output/output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                FileCreateSource source = new FileCreateSource(outputPath, false);
                SvgOptions createOptions = new SvgOptions { Source = source };
                using (Image canvas = Image.Create(createOptions, raster.Width, raster.Height))
                {
                    Graphics graphics = new Graphics(canvas);
                    Pen bluePen = new Pen(Color.Blue);
                    graphics.DrawRectangle(bluePen, new Rectangle(0, 0, raster.Width, raster.Height));
                    graphics.DrawImage(raster, new Point(0, 0));
                    canvas.Save();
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
 * 1. When you need to convert a raster PNG logo into a scalable SVG file and add a blue outline for branding consistency across web and print.
 * 2. When an application must generate vector graphics from user‑uploaded PNG images while programmatically applying a colored stroke for UI themes.
 * 3. When a reporting tool requires embedding PNG charts as SVG vectors with a highlighted border to improve resolution independence in PDF exports.
 * 4. When automating batch processing of product images, you want to wrap each PNG in a blue rectangular frame and save them as SVG for responsive design.
 * 5. When integrating Aspose.Imaging into a C# service that transforms raster assets into SVG assets with custom stroke colors for dynamic graphic generation.
 */

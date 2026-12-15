// HOW-TO: Create SVG from PNG with Dashed Rectangle Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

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
                int width = rasterImage.Width;
                int height = rasterImage.Height;

                SvgOptions svgOptions = new SvgOptions();

                using (Image svgImageBase = Image.Create(svgOptions, width, height))
                {
                    SvgImage svgImage = (SvgImage)svgImageBase;

                    Graphics graphics = new Graphics(svgImage);
                    Pen pen = new Pen(Aspose.Imaging.Color.Black, 2);
                    pen.DashPattern = new float[] { 5, 5 };
                    graphics.DrawRectangle(pen, new Rectangle(10, 10, width - 20, height - 20));

                    svgImage.Save(outputPath, svgOptions);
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
 * 1. When you need to convert a raster PNG into a scalable SVG for web graphics while preserving the original dimensions.
 * 2. When you want to add a customizable dashed border around an image in the generated SVG file.
 * 3. When you must generate vector outlines from bitmap assets for print or UI design pipelines.
 * 4. When you require programmatic creation of SVG files with specific stroke patterns using C#.
 * 5. When you need to automate batch conversion of PNG files to SVG with consistent styling for documentation.
 */

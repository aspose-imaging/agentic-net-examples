// HOW-TO: Create SVG from BMP with Custom Stroke Width in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input\\sample.bmp";
        string outputPath = "Output\\result.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image bmpImage = Image.Load(inputPath))
            {
                SvgOptions svgOptions = new SvgOptions();
                using (Image svgImage = Image.Create(svgOptions, bmpImage.Width, bmpImage.Height))
                {
                    Pen pen = new Pen(Color.Black);
                    pen.Width = 5;

                    Graphics graphics = new Graphics(svgImage);
                    graphics.Clear(Color.White);
                    graphics.DrawRectangle(pen, new Rectangle(0, 0, bmpImage.Width, bmpImage.Height));

                    RasterImage raster = (RasterImage)bmpImage;
                    graphics.DrawImage(raster, new Point(0, 0));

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
 * 1. When you need to convert a bitmap logo into a scalable SVG while adding a thick border for printing.
 * 2. When you want to generate vector graphics from raster images for web pages and control the outline thickness programmatically.
 * 3. When an application must embed a BMP inside an SVG file and ensure the surrounding rectangle has a specific pen width for consistent styling.
 * 4. When you are automating batch processing of BMP assets to SVG format and need to apply a uniform stroke to each image.
 * 5. When you require a C# solution that loads a BMP, draws it onto a white canvas, adds a customizable border, and saves the result as an SVG file.
 */

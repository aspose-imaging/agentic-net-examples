// HOW-TO: Fill Combined Rectangle and Ellipse Path on PNG Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                GraphicsPath path = new GraphicsPath();

                Figure figure = new Figure();

                RectangleF rect = new RectangleF(50, 50, 200, 150);
                RectangleShape rectShape = new RectangleShape(rect);
                figure.AddShape(rectShape);

                EllipseShape ellipseShape = new EllipseShape(new RectangleF(100, 100, 150, 100));
                figure.AddShape(ellipseShape);

                path.AddFigure(figure);

                using (SolidBrush brush = new SolidBrush(Color.Black))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.FillPath(brush, path);
                }

                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to overlay a solid black shape composed of a rectangle and an ellipse onto an existing PNG for a custom badge or logo.
 * 2. When generating dynamic graphics such as button backgrounds where multiple vector shapes must be filled together in a raster image.
 * 3. When creating a mask or stencil by filling combined geometric paths on a PNG before applying further image processing steps.
 * 4. When programmatically adding a simple watermark consisting of combined shapes to product images in a .NET e‑commerce application.
 * 5. When building a report that requires drawing complex vector outlines on a PNG chart, using Aspose.Imaging’s GraphicsPath and FillPath methods.
 */

// HOW-TO: Draw a Yellow Star Overlay on PNG Image with Aspose.Imaging C# (Aspose.Imaging for .NET)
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);

                GraphicsPath path = new GraphicsPath();
                Figure figure = new Figure();

                PointF[] points = new PointF[]
                {
                    new PointF(50, 0),
                    new PointF(61, 35),
                    new PointF(98, 35),
                    new PointF(68, 57),
                    new PointF(79, 91),
                    new PointF(50, 70),
                    new PointF(21, 91),
                    new PointF(32, 57),
                    new PointF(2, 35),
                    new PointF(39, 35)
                };

                figure.AddShape(new PolygonShape(points));
                path.AddFigure(figure);

                Pen pen = new Pen(Color.Yellow, 3);
                graphics.DrawPath(pen, path);

                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to add a decorative yellow star watermark to a PNG logo before publishing it online.
 * 2. When you want to programmatically overlay a star‑shaped border on product photos in a C# batch‑processing pipeline.
 * 3. When you are generating custom badge icons and need to draw a star shape directly onto existing PNG assets using Aspose.Imaging.
 * 4. When you must create a visual highlight on screenshots by drawing a colored star annotation with C# graphics primitives.
 * 5. When you are building a .NET application that adds festive star decorations to user‑uploaded images for holiday promotions.
 */

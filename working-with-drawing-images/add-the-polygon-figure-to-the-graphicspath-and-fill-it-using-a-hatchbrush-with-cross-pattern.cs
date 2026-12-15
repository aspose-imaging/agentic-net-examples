// HOW-TO: Create PNG with Filled Black Triangle Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output\\output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Create(new PngOptions(), 500, 500))
            {
                var graphicsPath = new GraphicsPath();

                var figure = new Figure();

                var points = new PointF[]
                {
                    new PointF(100, 100),
                    new PointF(400, 100),
                    new PointF(250, 400)
                };

                var polygonShape = new PolygonShape(points);
                figure.AddShape(polygonShape);
                graphicsPath.AddFigure(figure);

                using (var solidBrush = new SolidBrush(Color.Black))
                {
                    var graphics = new Graphics(image);
                    graphics.Clear(Color.White);
                    graphics.FillPath(solidBrush, graphicsPath);
                }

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
 * 1. When you need to programmatically generate a PNG badge that contains a solid black triangular logo for a web application.
 * 2. When creating dynamic report graphics that require drawing custom polygon shapes, such as arrows or markers, directly onto an image file.
 * 3. When building a server‑side image processing service that produces simple geometric illustrations, like a filled triangle, without using external design tools.
 * 4. When automating the creation of placeholder images with specific shapes and colors for UI mockups or testing image upload features.
 * 5. When integrating Aspose.Imaging into a C# application to render vector‑based shapes into raster PNG files for printing or PDF embedding.
 */

// HOW-TO: Get Bounding Rectangle of GraphicsPath and Draw to PNG in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var graphicsPath = new GraphicsPath();
            var figure = new Figure();
            var rectShape = new RectangleShape(new RectangleF(50, 50, 200, 100));
            figure.AddShape(rectShape);
            graphicsPath.AddFigure(figure);

            var bounds = graphicsPath.GetBounds(new Matrix());
            Console.WriteLine($"Bounds: X={bounds.X}, Y={bounds.Y}, Width={bounds.Width}, Height={bounds.Height}");

            using (var image = Image.Create(new PngOptions(), 300, 200))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);
                var pen = new Pen(Color.Black);
                graphics.DrawPath(pen, graphicsPath);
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
 * 1. When you need to calculate the exact area of a drawn shape to align text or other graphics precisely on a PNG image.
 * 2. When you want to programmatically determine the bounding box of a custom vector path before exporting it as a raster PNG file.
 * 3. When you are building a diagram editor that must place icons or labels relative to the outer edges of user‑drawn rectangles.
 * 4. When you need to clear a canvas, draw a shape, and save the result while ensuring the shape fits within a known rectangle for further processing.
 * 5. When you are generating thumbnails and must know the shape’s dimensions to add padding or crop the image consistently.
 */

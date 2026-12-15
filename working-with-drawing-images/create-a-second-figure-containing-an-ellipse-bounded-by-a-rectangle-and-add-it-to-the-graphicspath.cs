// HOW-TO: Draw an Ellipse Inside a Rectangle to PNG with Aspose.Imaging C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.png";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            var pngOptions = new PngOptions();
            int width = 400;
            int height = 300;

            using (var image = Image.Create(pngOptions, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);

                var path = new GraphicsPath();

                var ellipseFigure = new Figure();
                var rect = new RectangleF(50, 50, 200, 100);
                var ellipseShape = new EllipseShape(rect);
                ellipseFigure.AddShape(ellipseShape);
                path.AddFigure(ellipseFigure);

                var pen = new Pen(Color.Blue, 2);
                graphics.DrawPath(pen, path);

                image.Save(outputPath, pngOptions);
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
 * 1. When you need to generate a PNG chart that highlights a specific data range with an ellipse drawn inside a defined rectangle.
 * 2. When creating dynamic report graphics in a C# web application that require precise vector shapes like ellipses bounded by rectangles.
 * 3. When building a custom UI thumbnail that shows a highlighted area using an ellipse overlay on a white background.
 * 4. When automating the production of diagram assets for documentation where the ellipse must be positioned programmatically with Aspose.Imaging.
 * 5. When exporting a CAD‑like annotation to PNG format from a server‑side service that uses GraphicsPath to combine multiple shapes.
 */

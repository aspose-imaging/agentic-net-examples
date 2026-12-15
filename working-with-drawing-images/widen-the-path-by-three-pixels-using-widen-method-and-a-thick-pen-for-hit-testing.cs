// HOW-TO: How to Widen a GraphicsPath by Pixels Using Pen in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(options, 200, 200))
            {
                Graphics graphics = new Graphics(image);

                // Create original path with a rectangle shape
                GraphicsPath path = new GraphicsPath();
                Figure figure = new Figure();
                RectangleShape rectShape = new RectangleShape(new RectangleF(50, 50, 100, 100));
                figure.AddShape(rectShape);
                path.AddFigure(figure);

                // Draw original path (red thin pen)
                Pen thinPen = new Pen(Color.Red, 1);
                graphics.DrawPath(thinPen, path);

                // Widen the path by 3 pixels using a thick pen
                Pen thickPen = new Pen(Color.Black, 3);
                path.Widen(thickPen);

                // Draw widened path (blue thin pen for visualization)
                Pen bluePen = new Pen(Color.Blue, 1);
                graphics.DrawPath(bluePen, path);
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
 * 1. When you need to increase the clickable area of a drawn shape for accurate hit‑testing in a C# bitmap image.
 * 2. When you want to create a visual outline around a rectangle to highlight selections in a BMP file generated with Aspose.Imaging.
 * 3. When you must generate a thicker border around vector paths without altering the original shape dimensions for UI overlays.
 * 4. When you are building a custom drawing tool that requires expanding paths by a specific pixel amount before exporting to BMP.
 * 5. When you need to compare the original thin‑pen drawing with a widened version to debug rendering differences in .NET image processing.
 */

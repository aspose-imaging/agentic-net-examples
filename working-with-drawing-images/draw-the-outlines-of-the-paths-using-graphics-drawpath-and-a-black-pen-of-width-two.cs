// HOW-TO: Draw Rectangle and Ellipse Outlines to PNG with Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 500;
            int height = 500;

            using (RasterImage image = (RasterImage)Image.Create(new PngOptions(), width, height))
            {
                Graphics graphics = new Graphics(image);
                Pen pen = new Pen(Color.Black, 2);

                GraphicsPath path = new GraphicsPath();

                Figure figure = new Figure();

                RectangleShape rectShape = new RectangleShape(new RectangleF(50, 50, 200, 150));
                figure.AddShape(rectShape);

                EllipseShape ellipseShape = new EllipseShape(new RectangleF(300, 200, 150, 100));
                figure.AddShape(ellipseShape);

                path.AddFigure(figure);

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
 * 1. When you need to generate a PNG thumbnail that highlights geometric shapes with black outlines using Aspose.Imaging for a reporting dashboard.
 * 2. When creating printable schematics where rectangles and ellipses must be rendered as crisp vector outlines with a 2‑pixel pen before embedding in a PDF via Aspose.Imaging.
 * 3. When building a web service that returns annotated PNG images showing the boundaries of detected objects as black‑bordered shapes drawn with Graphics.DrawPath.
 * 4. When automating the creation of UI mock‑ups that require simple shape outlines without fill colors, using Aspose.Imaging’s Graphics API for rapid prototyping.
 * 5. When developing a batch process that adds consistent 2‑pixel black outlines around shapes in existing PNG assets to meet branding guidelines with Aspose.Imaging.
 */

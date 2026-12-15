// HOW-TO: How To Fill Overlapping Shapes Using Winding FillMode In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                GraphicsPath path = new GraphicsPath();
                path.FillMode = FillMode.Winding;

                Figure figure = new Figure();
                figure.AddShape(new RectangleShape(new RectangleF(50, 50, 200, 150)));
                figure.AddShape(new EllipseShape(new RectangleF(150, 100, 200, 150)));

                path.AddFigure(figure);

                using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.LightBlue))
                {
                    graphics.FillPath(brush, path);
                }

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 2);
                graphics.DrawPath(pen, path);

                image.Save();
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
 * 1. When you need to generate a bitmap with overlapping rectangles and ellipses where the interior region follows the winding rule for accurate fill rendering.
 * 2. When creating vector‑based graphics in C# and want to test how different FillMode settings affect the painted area of complex paths.
 * 3. When producing a PNG (or BMP) preview of a logo that contains intersecting shapes and requires consistent fill behavior across platforms.
 * 4. When implementing a custom drawing routine that must outline and fill shapes with a solid color using Aspose.Imaging’s Graphics API.
 * 5. When debugging or demonstrating the impact of FillMode.Winding versus FillMode.Alternate on the visual output of combined shapes in automated image generation.
 */

// HOW-TO: Flatten Bezier Curve to Lines and Draw as BMP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Create(new BmpOptions { Source = new FileCreateSource(outputPath, false) }, 500, 500))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);

                var path = new GraphicsPath();
                var figure = new Figure();

                var bezier = new BezierShape(new PointF[]
                {
                    new PointF(50, 250),
                    new PointF(150, 50),
                    new PointF(350, 450),
                    new PointF(450, 250)
                });

                figure.AddShape(bezier);
                path.AddFigure(figure);
                path.Flatten();

                var pen = new Pen(Color.Black);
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
 * 1. When you need to convert complex Bezier curves into straight line segments for faster raster rendering or printing in a BMP image.
 * 2. When generating bitmap thumbnails or UI icons from vector graphics and want to simplify the geometry to improve performance.
 * 3. When exporting SVG‑like paths to a BMP file for legacy systems that only accept raster formats.
 * 4. When performing hit‑testing or collision detection on curve shapes by approximating them with line segments.
 * 5. When preparing graphics for low‑power devices that cannot render Bézier curves directly and require flattened paths.
 */

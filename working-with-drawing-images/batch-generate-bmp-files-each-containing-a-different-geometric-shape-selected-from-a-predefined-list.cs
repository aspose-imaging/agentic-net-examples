// HOW-TO: Create Multiple BMP Images with Different Shapes Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputDir = "GeneratedImages";
            Directory.CreateDirectory(outputDir);

            int width = 200;
            int height = 200;

            // Line
            string linePath = Path.Combine(outputDir, "line.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(linePath));
            BmpOptions lineOptions = new BmpOptions();
            lineOptions.Source = new FileCreateSource(linePath, false);
            using (Image lineImage = Image.Create(lineOptions, width, height))
            {
                Graphics graphics = new Graphics(lineImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawLine(pen, new Point(10, 10), new Point(190, 190));
                lineImage.Save();
            }

            // Rectangle
            string rectPath = Path.Combine(outputDir, "rectangle.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(rectPath));
            BmpOptions rectOptions = new BmpOptions();
            rectOptions.Source = new FileCreateSource(rectPath, false);
            using (Image rectImage = Image.Create(rectOptions, width, height))
            {
                Graphics graphics = new Graphics(rectImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawRectangle(pen, new RectangleF(20, 20, 160, 120));
                rectImage.Save();
            }

            // Ellipse
            string ellipsePath = Path.Combine(outputDir, "ellipse.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(ellipsePath));
            BmpOptions ellipseOptions = new BmpOptions();
            ellipseOptions.Source = new FileCreateSource(ellipsePath, false);
            using (Image ellipseImage = Image.Create(ellipseOptions, width, height))
            {
                Graphics graphics = new Graphics(ellipseImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawEllipse(pen, new RectangleF(20, 20, 160, 120));
                ellipseImage.Save();
            }

            // Polygon
            string polygonPath = Path.Combine(outputDir, "polygon.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(polygonPath));
            BmpOptions polygonOptions = new BmpOptions();
            polygonOptions.Source = new FileCreateSource(polygonPath, false);
            using (Image polygonImage = Image.Create(polygonOptions, width, height))
            {
                Graphics graphics = new Graphics(polygonImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                PointF[] points = new PointF[]
                {
                    new PointF(100, 20),
                    new PointF(180, 180),
                    new PointF(20, 180)
                };
                graphics.DrawPolygon(pen, points);
                polygonImage.Save();
            }

            // Bezier
            string bezierPath = Path.Combine(outputDir, "bezier.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(bezierPath));
            BmpOptions bezierOptions = new BmpOptions();
            bezierOptions.Source = new FileCreateSource(bezierPath, false);
            using (Image bezierImage = Image.Create(bezierOptions, width, height))
            {
                Graphics graphics = new Graphics(bezierImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawBezier(pen,
                    new PointF(20, 180),
                    new PointF(20, 20),
                    new PointF(180, 20),
                    new PointF(180, 180));
                bezierImage.Save();
            }

            // Arc
            string arcPath = Path.Combine(outputDir, "arc.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(arcPath));
            BmpOptions arcOptions = new BmpOptions();
            arcOptions.Source = new FileCreateSource(arcPath, false);
            using (Image arcImage = Image.Create(arcOptions, width, height))
            {
                Graphics graphics = new Graphics(arcImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawArc(pen, new RectangleF(20, 20, 160, 120), 0, 180);
                arcImage.Save();
            }

            // Pie
            string piePath = Path.Combine(outputDir, "pie.bmp");
            Directory.CreateDirectory(Path.GetDirectoryName(piePath));
            BmpOptions pieOptions = new BmpOptions();
            pieOptions.Source = new FileCreateSource(piePath, false);
            using (Image pieImage = Image.Create(pieOptions, width, height))
            {
                Graphics graphics = new Graphics(pieImage);
                graphics.Clear(Color.White);
                Pen pen = new Pen(Color.Black);
                graphics.DrawPie(pen, new RectangleF(20, 20, 160, 120), 0, 90);
                pieImage.Save();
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
 * 1. When you need to generate placeholder graphics for UI components, such as icons showing a line, rectangle, or ellipse, you can batch‑create BMP files with Aspose.Imaging in C#.
 * 2. When an automated testing suite requires simple geometric images to verify rendering pipelines, this code quickly produces a set of BMP shapes.
 * 3. When a reporting tool must embed basic diagrams (e.g., flow‑chart symbols) into legacy BMP documents, you can generate them programmatically.
 * 4. When a game developer wants to create sprite assets for collision masks that consist of basic shapes, this approach creates the BMP files in a single run.
 * 5. When a batch‑processing job needs to supply sample images for machine‑learning training or image‑processing benchmarks, the code produces consistent BMP files with predefined shapes.
 */

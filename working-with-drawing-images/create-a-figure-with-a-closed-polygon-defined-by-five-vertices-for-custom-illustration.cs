// HOW-TO: Create a PNG with Custom Five‑Point Polygon Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded output path
            string outputPath = "output\\output.png";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Define polygon vertices
            PointF[] vertices = new PointF[]
            {
                new PointF(50, 50),
                new PointF(200, 30),
                new PointF(350, 100),
                new PointF(300, 300),
                new PointF(100, 250)
            };

            // Calculate canvas size based on vertices
            int maxX = 0;
            int maxY = 0;
            foreach (var pt in vertices)
            {
                if (pt.X > maxX) maxX = (int)pt.X;
                if (pt.Y > maxY) maxY = (int)pt.Y;
            }
            int canvasWidth = maxX + 50;
            int canvasHeight = maxY + 50;

            // Create PNG options
            PngOptions pngOptions = new PngOptions();

            // Create image canvas
            using (RasterImage image = (RasterImage)Image.Create(pngOptions, canvasWidth, canvasHeight))
            {
                // Create graphics object
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                // Create polygon shape
                PolygonShape polygon = new PolygonShape(vertices);

                // Create figure and add shape
                Figure figure = new Figure();
                figure.AddShape(polygon);

                // Create graphics path and add figure
                GraphicsPath path = new GraphicsPath();
                path.AddFigure(figure);

                // Draw and fill the polygon
                Pen pen = new Pen(Color.Black, 2);
                graphics.DrawPath(pen, path);
                using (SolidBrush brush = new SolidBrush(Color.LightBlue))
                {
                    graphics.FillPath(brush, path);
                }

                // Save the image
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
 * 1. When you need to generate a dynamic PNG badge with a custom five‑vertex shape for branding or UI icons.
 * 2. When you want to programmatically draw and fill a closed polygon on a raster canvas for map overlays or diagram annotations.
 * 3. When you must export a vector‑defined shape as a pixel‑perfect PNG for printing or web publishing without using external design tools.
 * 4. When you are building a server‑side image service that creates custom shape masks for photo editing or watermarking.
 * 5. When you require precise control over canvas size and polygon coordinates while creating graphics for scientific visualizations or game assets.
 */

// HOW-TO: Draw Polygon With Rounded Line Joins On BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "output\\polygon.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (RasterImage image = (RasterImage)Image.Create(options, width, height))
            {
                // Fill background with white
                int[] whitePixels = Enumerable.Repeat(Aspose.Imaging.Color.White.ToArgb(), width * height).ToArray();
                var rect = new Rectangle(0, 0, width, height);
                image.SaveArgb32Pixels(rect, whitePixels);

                Graphics graphics = new Graphics(image);

                // Pen with custom line join style
                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 5);
                pen.LineJoin = LineJoin.Round;

                // Polygon points
                Point[] points = new Point[]
                {
                    new Point(50, 50),
                    new Point(350, 50),
                    new Point(300, 250),
                    new Point(100, 250)
                };

                graphics.DrawPolygon(pen, points);

                // Save the image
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
 * 1. When you need to generate a BMP diagram that highlights a shape with smooth, rounded corners for a technical report.
 * 2. When creating custom icons or UI elements where a polygon must have rounded joins to improve visual quality.
 * 3. When automating batch processing of map overlays that require consistent line‑join styling in BMP files.
 * 4. When exporting engineering schematics to BMP format and you want the edges of polygons to appear anti‑aliased with a round join style.
 * 5. When building a server‑side service that returns BMP images of geometric shapes with a specific pen thickness and line‑join configuration.
 */

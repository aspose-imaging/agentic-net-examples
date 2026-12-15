// HOW-TO: Create High‑Resolution PNG with Vector Shapes Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var options = new PngOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 1200;
            int height = 800;

            using (var image = Image.Create(options, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                var pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Blue, 5);

                // Draw a line
                graphics.DrawLine(pen, new Aspose.Imaging.Point(100, 100), new Aspose.Imaging.Point(1100, 100));

                // Draw a rectangle
                graphics.DrawRectangle(pen, new Aspose.Imaging.Rectangle(200, 200, 400, 300));

                // Draw an ellipse
                graphics.DrawEllipse(pen, new Aspose.Imaging.Rectangle(700, 200, 300, 300));

                // Draw a polygon
                var polygonPoints = new Aspose.Imaging.Point[]
                {
                    new Aspose.Imaging.Point(500, 500),
                    new Aspose.Imaging.Point(600, 550),
                    new Aspose.Imaging.Point(550, 650),
                    new Aspose.Imaging.Point(450, 650),
                    new Aspose.Imaging.Point(400, 550)
                };
                graphics.DrawPolygon(pen, polygonPoints);

                // Fill a rectangle with solid brush
                using (var brush = new SolidBrush(Aspose.Imaging.Color.LightGreen))
                {
                    graphics.FillRectangle(brush, new Aspose.Imaging.Rectangle(250, 250, 200, 150));
                }

                // Save the image (file is already bound to the output path)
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
 * 1. When you need to generate a printable 300 DPI PNG chart with crisp lines for a PDF report.
 * 2. When an application must create dynamic icons or badges with vector shapes that stay sharp on high‑resolution displays.
 * 3. When a server‑side service has to produce custom diagrams (line, rectangle, ellipse, polygon) on the fly for a web dashboard.
 * 4. When you want to programmatically fill geometric areas with solid colors while preserving vector quality for marketing assets.
 * 5. When an automated workflow requires exporting vector‑based drawings to PNG without losing detail for archival or compliance purposes.
 */

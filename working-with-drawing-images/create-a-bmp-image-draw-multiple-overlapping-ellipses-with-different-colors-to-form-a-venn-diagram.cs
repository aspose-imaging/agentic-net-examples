// HOW-TO: Create BMP Venn Diagram with Overlapping Transparent Ellipses in C# (Aspose.Imaging for .NET)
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
            string outputPath = "venn_diagram.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };
            int width = 400;
            int height = 300;

            using (RasterImage canvas = (RasterImage)Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.White);

                // First ellipse - red semi-transparent
                using (SolidBrush brush1 = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    Rectangle rect1 = new Rectangle(50, 50, 200, 200);
                    graphics.FillEllipse(brush1, rect1);
                }
                Pen pen1 = new Pen(Color.Black, 2);
                graphics.DrawEllipse(pen1, new Rectangle(50, 50, 200, 200));

                // Second ellipse - green semi-transparent
                using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(128, 0, 255, 0)))
                {
                    Rectangle rect2 = new Rectangle(150, 50, 200, 200);
                    graphics.FillEllipse(brush2, rect2);
                }
                Pen pen2 = new Pen(Color.Black, 2);
                graphics.DrawEllipse(pen2, new Rectangle(150, 50, 200, 200));

                // Third ellipse - blue semi-transparent
                using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                {
                    Rectangle rect3 = new Rectangle(100, 120, 200, 200);
                    graphics.FillEllipse(brush3, rect3);
                }
                Pen pen3 = new Pen(Color.Black, 2);
                graphics.DrawEllipse(pen3, new Rectangle(100, 120, 200, 200));

                canvas.Save();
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
 * 1. When you need to generate a BMP file that visualizes set relationships as a Venn diagram for a report or presentation.
 * 2. When you want to programmatically draw semi‑transparent overlapping circles with custom colors to illustrate data intersections in a .NET application.
 * 3. When you have to create a static image for a web page or email that shows three‑way overlap using Aspose.Imaging’s raster graphics API.
 * 4. When you need to export a diagram as a BMP image for legacy systems that only accept bitmap files.
 * 5. When you are building automated documentation or tutorials that require dynamically generated example images of overlapping ellipses.
 */

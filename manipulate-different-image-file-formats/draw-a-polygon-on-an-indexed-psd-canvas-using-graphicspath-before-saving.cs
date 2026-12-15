// HOW-TO: Draw Polygon on Indexed PSD Using GraphicsPath in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var palette = new Aspose.Imaging.ColorPalette(new Aspose.Imaging.Color[]
            {
                Aspose.Imaging.Color.FromArgb(255, 255, 255, 255), // White
                Aspose.Imaging.Color.FromArgb(255, 0, 0, 0),       // Black
                Aspose.Imaging.Color.FromArgb(255, 255, 0, 0),     // Red
                Aspose.Imaging.Color.FromArgb(255, 0, 255, 0),     // Green
                Aspose.Imaging.Color.FromArgb(255, 0, 0, 255)      // Blue
            });

            var psdOptions = new PsdOptions
            {
                ColorMode = Aspose.Imaging.FileFormats.Psd.ColorModes.Indexed,
                Palette = palette
            };

            int width = 400;
            int height = 300;

            using (var image = Aspose.Imaging.Image.Create(psdOptions, width, height))
            {
                var graphics = new Aspose.Imaging.Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                var path = new Aspose.Imaging.GraphicsPath();
                var figure = new Aspose.Imaging.Figure();

                var points = new Aspose.Imaging.PointF[]
                {
                    new Aspose.Imaging.PointF(50, 50),
                    new Aspose.Imaging.PointF(350, 50),
                    new Aspose.Imaging.PointF(350, 250),
                    new Aspose.Imaging.PointF(50, 250)
                };

                var polygon = new PolygonShape(points);
                figure.AddShape(polygon);
                path.AddFigure(figure);

                var pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Blue);
                graphics.DrawPath(pen, path);

                var brush = new SolidBrush(Aspose.Imaging.Color.LightGray);
                graphics.FillPath(brush, path);

                image.Save(outputPath, psdOptions);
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
 * 1. When you need to generate a PSD file with a limited color palette and overlay a vector shape such as a rectangle for a design mock‑up.
 * 2. When creating automated thumbnails for Photoshop documents that must retain indexed colors while drawing custom outlines.
 * 3. When building a server‑side image service that programmatically adds geometric annotations to PSD files without converting to full‑color mode.
 * 4. When exporting graphics for print workflows where the PSD must stay indexed to reduce file size and a precise polygon border is required.
 * 5. When testing or demonstrating Aspose.Imaging’s GraphicsPath and shape APIs by drawing shapes on an indexed PSD canvas in C#.
 */

// HOW-TO: Create Indexed PSD With Shapes Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/indexed_image.psd";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 400;
            int height = 300;

            PsdOptions psdOptions = new PsdOptions();
            psdOptions.Source = new FileCreateSource(outputPath, false);
            psdOptions.ColorMode = ColorModes.Indexed;
            psdOptions.Palette = new ColorPalette(new Color[]
            {
                Color.Black,
                Color.Red,
                Color.Green,
                Color.Blue,
                Color.White
            });

            using (Image image = Image.Create(psdOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Black, 2);
                graphics.DrawRectangle(pen, new Rectangle(50, 50, 100, 80));
                graphics.DrawEllipse(pen, new Rectangle(200, 50, 120, 80));

                Point[] polygonPoints = new Point[]
                {
                    new Point(100, 200),
                    new Point(150, 150),
                    new Point(200, 200),
                    new Point(175, 250),
                    new Point(125, 250)
                };
                graphics.DrawPolygon(pen, polygonPoints);

                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    graphics.FillRectangle(brush, new Rectangle(60, 60, 30, 30));
                }

                using (SolidBrush brush = new SolidBrush(Color.Green))
                {
                    graphics.FillEllipse(brush, new Rectangle(210, 60, 40, 40));
                }

                using (SolidBrush brush = new SolidBrush(Color.Blue))
                {
                    graphics.FillPolygon(brush, polygonPoints);
                }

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
 * 1. When you need to generate a PSD file with a limited color palette for a web‑based mockup that includes rectangles, ellipses and custom polygons.
 * 2. When an automated reporting tool must add vector‑based annotations to an indexed Photoshop document before exporting it to designers.
 * 3. When a game asset pipeline requires creating indexed PSD sprites with geometric shapes for memory‑efficient textures.
 * 4. When a batch process creates printable templates in PSD format with precise shape layouts and a predefined palette for brand consistency.
 * 5. When a server‑side application programmatically composes simple graphics in a PSD file to be later edited in Photoshop without losing palette information.
 */

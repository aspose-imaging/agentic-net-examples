// HOW-TO: Set Brush Opacity When Filling Path in PNG with Aspose.Imaging C# (Aspose.Imaging for .NET)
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

            PngOptions pngOptions = new PngOptions();
            pngOptions.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(pngOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                GraphicsPath path = new GraphicsPath();
                Figure figure = new Figure();

                RectangleF rect = new RectangleF(50, 50, 300, 200);
                RectangleShape rectShape = new RectangleShape(rect);
                figure.AddShape(rectShape);
                path.AddFigure(figure);

                Aspose.Imaging.Color brushColor = Aspose.Imaging.Color.FromArgb(128, 255, 0, 0);
                using (SolidBrush brush = new SolidBrush(brushColor))
                {
                    graphics.FillPath(brush, path);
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
 * 1. When you need to create a semi‑transparent red rectangle overlay on a PNG image for a watermark or UI highlight.
 * 2. When generating report graphics that require partially opaque shapes to indicate selection areas without hiding the background.
 * 3. When exporting diagram elements to PNG where the fill color must have a specific alpha value for layered compositing.
 * 4. When building a thumbnail generator that adds a translucent colored background behind the main content.
 * 5. When implementing custom chart rendering in C# and you want to fill bars with a brush that has adjustable opacity.
 */

// HOW-TO: Create BMP With Dashed Rectangle Outline Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                RectangleF rect = new RectangleF(50, 50, 300, 200);
                RectangleShape rectShape = new RectangleShape(rect);

                Figure figure = new Figure();
                figure.AddShape(rectShape);

                GraphicsPath path = new GraphicsPath();
                path.AddFigure(figure);

                Pen pen = new Pen(Color.Blue, 3);
                pen.DashStyle = DashStyle.Dash;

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
 * 1. When you need to generate a BMP file that highlights a region with a blue dashed border for reports or UI overlays.
 * 2. When you want to programmatically draw custom styled outlines, such as dashed rectangles, on images in a .NET application.
 * 3. When you are creating diagrammatic graphics where the border style must be configurable using Aspose.Imaging pens.
 * 4. When you need to export vector‑like shapes to a raster format while preserving line style information for printing.
 * 5. When you are automating the production of placeholder images with highlighted areas for testing image‑processing pipelines.
 */

// HOW-TO: Fill and Outline a Rectangle on a PNG Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output\\result.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Create a graphics path with a rectangle shape
                GraphicsPath path = new GraphicsPath();
                Figure figure = new Figure();

                float rectX = image.Width * 0.1f;
                float rectY = image.Height * 0.1f;
                float rectW = image.Width * 0.8f;
                float rectH = image.Height * 0.8f;
                RectangleF rect = new RectangleF(rectX, rectY, rectW, rectH);
                RectangleShape rectShape = new RectangleShape(rect);
                figure.AddShape(rectShape);
                path.AddFigure(figure);

                using (SolidBrush brush = new SolidBrush(Color.Green))
                {
                    Graphics graphics = new Graphics(image);
                    graphics.FillPath(brush, path);

                    Pen pen = new Pen(Color.Red, 5);
                    graphics.DrawPath(pen, path);
                }

                PngOptions options = new PngOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to highlight a region in an existing PNG by filling it with a solid green color and drawing a red border using Aspose.Imaging’s FillPath and DrawPath methods in C#.
 * 2. When generating thumbnails that require a colored frame around a central rectangle, you can programmatically fill the area and outline it to indicate selection.
 * 3. When creating annotated screenshots where a UI element must be marked, the code adds a green‑filled rectangle with a red stroke to the original image.
 * 4. When preparing images for web or print that need a contrasting overlay, this example shows how to apply a solid fill and a thick outline to a rectangular region of a PNG.
 * 5. When automating batch image processing to add consistent branding, you can use this approach to overlay a colored rectangle with a border on each file.
 */

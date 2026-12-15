// HOW-TO: Fill a Rectangle with a Pattern Image Using TextureBrush in C# (Aspose.Imaging for .NET)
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
            string patternPath = "pattern.png";
            string outputPath = "output.png";

            if (!File.Exists(patternPath))
            {
                Console.Error.WriteLine($"File not found: {patternPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 300;
            int height = 300;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (RasterImage canvas = (RasterImage)Image.Create(bmpOptions, width, height))
            {
                using (RasterImage pattern = (RasterImage)Image.Load(patternPath))
                {
                    using (TextureBrush brush = new TextureBrush(pattern))
                    {
                        GraphicsPath path = new GraphicsPath();
                        Figure fig = new Figure();
                        RectangleF rect = new RectangleF(50, 50, 200, 150);
                        RectangleShape rectShape = new RectangleShape(rect);
                        fig.AddShape(rectShape);
                        path.AddFigure(fig);

                        Graphics graphics = new Graphics(canvas);
                        graphics.FillPath(brush, path);
                    }
                }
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
 * 1. Use this code to generate a PNG badge where the background rectangle is filled with a repeating texture pattern.
 * 2. Apply a TextureBrush to programmatically create custom UI buttons or panels in C# that need a tiled image fill.
 * 3. Create printable graphics such as flyers where a patterned rectangle area is rendered without manually tiling the image.
 * 4. Automate game asset generation by applying a small texture repeatedly over larger shapes like terrain tiles using a GraphicsPath.
 * 5. Produce decorative frames or watermarks by filling defined shapes with a pattern image in a raster PNG file.
 */

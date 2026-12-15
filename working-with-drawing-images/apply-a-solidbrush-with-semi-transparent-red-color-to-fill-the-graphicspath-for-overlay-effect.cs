// HOW-TO: Apply Semi Transparent Red Overlay To PNG Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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
        string inputPath = "input/input.png";
        string outputPath = "output/output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage rasterImage = (RasterImage)Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(rasterImage);

                GraphicsPath path = new GraphicsPath();
                Figure figure = new Figure();

                RectangleShape rectShape = new RectangleShape(new RectangleF(50, 50, 200, 200));
                figure.AddShape(rectShape);
                path.AddFigure(figure);

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    graphics.FillPath(brush, path);
                }

                PngOptions options = new PngOptions();
                rasterImage.Save(outputPath, options);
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
 * 1. When you need to highlight a region of a PNG image with a semi‑transparent red shade for UI feedback or reporting.
 * 2. When you want to add a red overlay to a specific rectangular area of a raster image before saving it as a PNG file.
 * 3. When you are generating watermarked screenshots where a translucent red box marks sensitive information.
 * 4. When you need to programmatically draw a colored annotation on an existing image using Aspose.Imaging’s GraphicsPath and SolidBrush in C#.
 * 5. When you are creating visual cues in a batch image‑processing pipeline that requires consistent semi‑transparent overlays across multiple PNG files.
 */

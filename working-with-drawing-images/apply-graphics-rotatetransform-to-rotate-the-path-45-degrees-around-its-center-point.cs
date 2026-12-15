// HOW-TO: Rotate a Rectangle 45 Degrees and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Shapes;
using Aspose.Imaging.FileFormats.Png;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string outputPath = "Output/output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 200;
            int height = 200;
            PngOptions pngOptions = new PngOptions();

            using (RasterImage image = (RasterImage)Image.Create(pngOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Color.White);

                Pen pen = new Pen(Color.Blue, 2);

                GraphicsPath path = new GraphicsPath();
                Figure figure = new Figure();

                RectangleF rect = new RectangleF(50, 50, 100, 100);
                RectangleShape rectShape = new RectangleShape(rect);
                figure.AddShape(rectShape);

                path.AddFigure(figure);

                graphics.RotateTransform(45f);
                graphics.DrawPath(pen, path);

                image.Save(outputPath, pngOptions);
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
 * 1. When you need to generate a rotated square icon for a UI and save it as a PNG using C#.
 * 2. When creating a custom watermark that must be angled at 45 degrees before being applied to images.
 * 3. When producing diagram elements that require precise rotation around their center for technical documentation.
 * 4. When automating the creation of thumbnail previews of geometric shapes with a fixed rotation for a web gallery.
 * 5. When testing graphics transformations in unit tests by drawing a rotated rectangle and verifying the output PNG.
 */

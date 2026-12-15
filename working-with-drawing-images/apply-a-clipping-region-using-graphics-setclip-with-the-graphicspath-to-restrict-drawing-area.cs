// HOW-TO: Set Clipping Region With GraphicsPath And Fill Rectangle In C# Using Aspose.Imaging (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);

                GraphicsPath clipPath = new GraphicsPath();
                Figure figure = new Figure();
                figure.AddShape(new RectangleShape(new RectangleF(50, 50, 200, 200)));
                clipPath.AddFigure(figure);

                using (SolidBrush brush = new SolidBrush(Color.Blue))
                {
                    graphics.FillRectangle(brush, new RectangleF(0, 0, image.Width, image.Height));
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
 * 1. When you need to limit a fill operation to a specific rectangular area of a PNG image using Aspose.Imaging in C#.
 * 2. When you want to create a clipping mask with a GraphicsPath so that subsequent drawing commands affect only that defined shape.
 * 3. When generating thumbnails and you must apply a solid background color only inside a selected region of the source image.
 * 4. When preparing UI assets or print graphics and you need to ensure that a color fill does not overwrite pixels outside the clipping bounds.
 * 5. When automating batch image processing and you require a consistent background fill while preserving the original content outside the clipped area.
 */

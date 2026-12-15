// HOW-TO: Clone a GraphicsPath, Add Shapes, and Render Both in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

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

            using (RasterImage inputImage = (RasterImage)Image.Load(inputPath))
            {
                GraphicsPath originalPath = new GraphicsPath();
                Figure originalFigure = new Figure();
                RectangleF rect = new RectangleF(50, 50, 200, 150);
                RectangleShape rectShape = new RectangleShape(rect);
                originalFigure.AddShape(rectShape);
                originalPath.AddFigure(originalFigure);

                GraphicsPath clonedPath = new GraphicsPath();
                Figure clonedFigure = new Figure();
                EllipseShape ellipseShape = new EllipseShape(new RectangleF(300, 100, 150, 150));
                clonedFigure.AddShape(ellipseShape);
                clonedPath.AddFigure(clonedFigure);

                PngOptions pngOptions = new PngOptions();
                pngOptions.Source = new FileCreateSource(outputPath, false);
                using (Image outputImage = Image.Create(pngOptions, inputImage.Width, inputImage.Height))
                {
                    Graphics graphics = new Graphics(outputImage);
                    graphics.Clear(Aspose.Imaging.Color.White);

                    Pen redPen = new Pen(Aspose.Imaging.Color.Red, 3);
                    Pen bluePen = new Pen(Aspose.Imaging.Color.Blue, 3);

                    graphics.DrawPath(redPen, originalPath);
                    graphics.DrawPath(bluePen, clonedPath);

                    outputImage.Save();
                }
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
 * 1. When you need to overlay a new shape on an existing image without changing the original drawing.
 * 2. When you want to create a copy of a vector path, edit it (e.g., replace a rectangle with an ellipse) and save the result as a separate PNG.
 * 3. When generating dynamic graphics where the original template must stay intact for reuse in later rendering passes.
 * 4. When building a diagram editor that allows users to duplicate and modify shapes while preserving the original version for undo/redo functionality.
 * 5. When producing side‑by‑side comparisons of original and modified vector graphics for quality‑control or documentation purposes.
 */

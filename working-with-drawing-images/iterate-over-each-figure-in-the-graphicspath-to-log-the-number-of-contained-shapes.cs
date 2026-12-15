// HOW-TO: Count Shapes in Each Figure of a GraphicsPath Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\input.bmp";
        string outputPath = "output\\output.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.Graphics graphics = new Aspose.Imaging.Graphics(image);

                Aspose.Imaging.GraphicsPath path = new Aspose.Imaging.GraphicsPath();

                Aspose.Imaging.Figure figure = new Aspose.Imaging.Figure();

                Aspose.Imaging.RectangleF rect = new Aspose.Imaging.RectangleF(10, 10, 100, 50);
                RectangleShape rectShape = new RectangleShape(rect);
                figure.AddShape(rectShape);

                path.AddFigure(figure);

                foreach (var fig in path.Figures)
                {
                    int shapeCount = fig.Shapes.Length;
                    Console.WriteLine($"Figure contains {shapeCount} shape(s).");
                }

                Aspose.Imaging.Pen pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black);
                graphics.DrawPath(pen, path);

                image.Save(outputPath);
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
 * 1. When generating a composite image you need to verify how many individual shapes each figure contributes before rendering.
 * 2. When debugging a vector drawing pipeline you want to log the shape count per figure to ensure figures are built correctly.
 * 3. When converting raster BMP files to vector overlays you may need to audit the number of shapes in each path for performance tuning.
 * 4. When creating dynamic diagrams in C# you can use this code to report figure complexity to adjust pen thickness or color.
 * 5. When processing large batches of images you might log shape counts to detect malformed or empty figures that could cause rendering errors.
 */

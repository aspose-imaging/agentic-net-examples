// HOW-TO: Shift a GraphicsPath by Offset and Draw on PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Shapes;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "input/input.png";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                Graphics graphics = new Graphics(image);

                GraphicsPath path = new GraphicsPath();

                Figure figure = new Figure();

                RectangleF rect = new RectangleF(50, 50, 200, 100);
                RectangleShape rectShape = new RectangleShape(rect);

                figure.AddShape(rectShape);
                path.AddFigure(figure);

                float offsetX = 30f;
                float offsetY = 20f;
                graphics.TranslateTransform(offsetX, offsetY);

                Pen pen = new Pen(Color.Blue, 3);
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
 * 1. When you need to reposition vector shapes on an existing PNG without modifying the original coordinates, you can apply TranslateTransform to shift the GraphicsPath before drawing.
 * 2. When generating dynamic reports that require moving a rectangle annotation by a specific X‑Y offset on a raster image, this code demonstrates how to offset and render it.
 * 3. When creating a batch process that adds watermarks or borders at a consistent offset to multiple PNG files, the TranslateTransform technique simplifies placement.
 * 4. When developing a UI preview that lets users drag shapes and you want to render the final positioned shape onto a saved PNG, you can use this approach to apply the final translation.
 * 5. When converting design layouts where elements must be shifted programmatically to align with a template grid before saving as PNG, the example shows the required steps.
 */

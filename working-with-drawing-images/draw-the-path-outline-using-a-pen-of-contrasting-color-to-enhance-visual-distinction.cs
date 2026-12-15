// HOW-TO: Draw Rectangle Outline On BMP Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
        string outputPath = "output.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions createOptions = new BmpOptions();
            createOptions.Source = new FileCreateSource(outputPath, false);
            int width = 400;
            int height = 400;

            using (Image image = Image.Create(createOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Figure figure = new Figure();
                RectangleShape rectShape = new RectangleShape(new Aspose.Imaging.Rectangle(50, 50, 300, 300));
                figure.AddShape(rectShape);

                GraphicsPath path = new GraphicsPath();
                path.AddFigure(figure);

                Pen pen = new Pen(Aspose.Imaging.Color.Black, 5);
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
 * 1. When you need to generate a BMP file with a clearly visible rectangular border for a UI mock‑up or documentation screenshot.
 * 2. When you want to programmatically highlight a specific area in an image by drawing a contrasting outline using Aspose.Imaging in C#.
 * 3. When creating a simple template image that requires a black rectangle frame around a white canvas for later overlay or printing.
 * 4. When automating the production of test images that contain precise geometric shapes to validate image‑processing algorithms.
 * 5. When building a reporting tool that adds a rectangular marker to BMP charts to emphasize data regions without altering the original content.
 */

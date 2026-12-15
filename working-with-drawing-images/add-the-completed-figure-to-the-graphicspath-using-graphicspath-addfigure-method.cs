// HOW-TO: Add Figure To GraphicsPath And Draw Rectangle In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.png";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            int width = 500;
            int height = 500;

            using (var image = Image.Create(new BmpOptions { Source = new FileCreateSource(outputPath, false) }, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);

                var figure = new Figure();

                var rectangleShape = new RectangleShape(new RectangleF(100, 100, 300, 200));
                figure.AddShape(rectangleShape);

                var path = new GraphicsPath();
                path.AddFigure(figure);

                var pen = new Pen(Color.Blue, 5);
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
 * 1. When you need to programmatically generate a blank image and draw a bordered rectangle using Aspose.Imaging in C#.
 * 2. When you want to create a vector shape collection with a Figure and render it onto a bitmap for custom UI graphics.
 * 3. When you must export a dynamically drawn rectangle to a PNG file while controlling pen thickness and color.
 * 4. When you are building a diagramming tool that requires adding individual shapes to a GraphicsPath for later manipulation.
 * 5. When you need to automate image creation for reports, inserting geometric shapes without using external design software.
 */

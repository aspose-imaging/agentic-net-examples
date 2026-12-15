// HOW-TO: Add a Rectangle Shape to a PNG Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = Image.Create(new PngOptions { Source = new FileCreateSource(outputPath, false) }, 400, 300))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Color.White);

                var path = new GraphicsPath();
                var figure = new Figure();

                var rectShape = new RectangleShape(new RectangleF(50, 50, 200, 100));
                figure.AddShape(rectShape);
                path.AddFigure(figure);

                var pen = new Pen(Color.Blue, 3);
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
 * 1. When you need to programmatically draw a blue rectangular border on a blank PNG canvas for a custom UI component or placeholder image.
 * 2. When generating dynamic report graphics that require precise rectangle coordinates, such as highlighting sections in a diagram.
 * 3. When creating batch‑processed product thumbnails that include a rectangular frame to indicate selection or focus.
 * 4. When building a server‑side image service that adds annotation rectangles to uploaded images before returning them to the client.
 * 5. When automating the production of printable assets like flyers or certificates where a fixed‑size rectangle must be drawn at a specific location.
 */

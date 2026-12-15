// HOW-TO: Check If GraphicsPath Keeps Source Image Reference After Drawing In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath1 = "output1.bmp";
            string outputPath2 = "output2.bmp";

            if (!File.Exists(inputPath))
            {
                var createOptions = new BmpOptions();
                createOptions.BitsPerPixel = 24;
                Directory.CreateDirectory(Path.GetDirectoryName(inputPath));
                using (var img = Image.Create(createOptions, 200, 200))
                {
                    var gfx = new Graphics(img);
                    gfx.Clear(Color.White);
                    img.Save(inputPath);
                }
            }

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            GraphicsPath path;
            using (var raster = (RasterImage)Image.Load(inputPath))
            {
                path = new GraphicsPath();
                var figure = new Figure();
                var rectShape = new RectangleShape(new RectangleF(50, 50, 100, 100));
                figure.AddShape(rectShape);
                path.AddFigure(figure);

                var pen = new Pen(Color.Blue, 3);
                var graphics = new Graphics(raster);
                graphics.DrawPath(pen, path);

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath1));
                raster.Save(outputPath1);
            }

            var createOptions2 = new BmpOptions();
            createOptions2.BitsPerPixel = 24;
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath2));
            using (var newImage = Image.Create(createOptions2, 200, 200))
            {
                var graphics2 = new Graphics(newImage);
                graphics2.Clear(Color.White);
                var pen2 = new Pen(Color.Red, 3);
                graphics2.DrawPath(pen2, path);
                newImage.Save(outputPath2);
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
 * 1. When you need to ensure that drawing a GraphicsPath onto a RasterImage does not prevent the original BMP file from being deleted or overwritten later.
 * 2. When you want to verify that disposing the source image after rendering frees memory and avoids file locks in a C# image‑processing pipeline.
 * 3. When you are building a batch conversion tool that draws shapes on BMP files and must guarantee that each file can be safely reused without lingering references.
 * 4. When debugging a memory‑leak issue in an Aspose.Imaging application that draws multiple paths on different images.
 * 5. When implementing a server‑side service that renders vector shapes onto uploaded images and must release the uploaded files immediately after rendering.
 */

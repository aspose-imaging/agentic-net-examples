// HOW-TO: Create BMP With Concentric Colored Ellipses In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "output/output.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions createOptions = new BmpOptions();
            createOptions.Source = new FileCreateSource(outputPath, false);

            int width = 500;
            int height = 500;

            using (Image image = Image.Create(createOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                int count = 10;
                int step = Math.Min(width, height) / (2 * count);

                for (int i = 0; i < count; i++)
                {
                    int ellipseWidth = width - 2 * i * step;
                    int ellipseHeight = height - 2 * i * step;
                    int x = i * step;
                    int y = i * step;

                    Aspose.Imaging.Color color = (i % 2 == 0) ? Aspose.Imaging.Color.Red : Aspose.Imaging.Color.Blue;
                    Pen pen = new Pen(color, 3);
                    graphics.DrawEllipse(pen, x, y, ellipseWidth, ellipseHeight);
                }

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
 * 1. When you need to generate a BMP file that visualizes nested shapes for a scientific report or UI mock‑up, this code draws concentric ellipses with alternating red and blue outlines.
 * 2. When an application must programmatically create a simple pattern‑based background image for a game or dashboard, the example shows how to use Aspose.Imaging to render layered ellipses into a BMP.
 * 3. When you want to produce test images for image‑processing algorithms that require known geometric features, the code creates a 500×500 BMP with precise ellipse dimensions and colors.
 * 4. When automating the creation of printable graphics such as stickers or labels that need a repeatable concentric design, this snippet demonstrates drawing and saving the pattern with C#.
 * 5. When integrating Aspose.Imaging into a batch job that generates multiple BMP assets with varying ellipse counts or colors, the example provides the core steps for setting up the canvas, drawing, and saving the file.
 */

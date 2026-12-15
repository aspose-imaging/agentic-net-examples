// HOW-TO: Draw Smooth S Shaped Bezier Curve On BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
        string outputPath = "output\\s_curve.bmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BmpOptions options = new BmpOptions();
            options.Source = new FileCreateSource(outputPath, false);

            int width = 400;
            int height = 300;

            using (Image image = Image.Create(options, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Blue, 2);

                PointF p1 = new PointF(50, 250);
                PointF p2 = new PointF(150, 50);
                PointF p3 = new PointF(250, 250);
                PointF p4 = new PointF(350, 50);

                graphics.DrawBezier(pen, p1, p2, p3, p4);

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
 * 1. When you need to programmatically generate a BMP file with a custom S‑shaped line for a diagram or UI element.
 * 2. When creating dynamic graphics such as flow‑chart connectors or decorative curves in a Windows service that outputs BMP images.
 * 3. When producing test images that contain precise Bezier curves to validate image‑processing algorithms or OCR preprocessing.
 * 4. When automating the creation of printable assets, like banners or labels, that require a smooth S‑curve drawn in a specific color and thickness.
 * 5. When integrating Aspose.Imaging into a C# application to render vector‑based shapes onto raster BMP files without using GDI+.
 */

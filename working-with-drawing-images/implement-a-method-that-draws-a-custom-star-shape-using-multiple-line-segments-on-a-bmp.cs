// HOW-TO: Draw a Custom Star Shape on BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/star.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 500;
            int height = 500;

            using (var image = Image.Create(bmpOptions, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                double cx = width / 2.0;
                double cy = height / 2.0;
                double outerRadius = Math.Min(width, height) * 0.4;
                double innerRadius = outerRadius * 0.5;

                var points = new List<Aspose.Imaging.Point>();
                for (int i = 0; i < 10; i++)
                {
                    double angle = Math.PI / 2 + i * Math.PI / 5;
                    double r = (i % 2 == 0) ? outerRadius : innerRadius;
                    int x = (int)(cx + r * Math.Cos(angle));
                    int y = (int)(cy - r * Math.Sin(angle));
                    points.Add(new Aspose.Imaging.Point(x, y));
                }

                var pen = new Aspose.Imaging.Pen(Aspose.Imaging.Color.Black, 2);
                for (int i = 0; i < points.Count; i++)
                {
                    var p1 = points[i];
                    var p2 = points[(i + 1) % points.Count];
                    graphics.DrawLine(pen, p1.X, p1.Y, p2.X, p2.Y);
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
 * 1. When you need to generate a star‑shaped logo or icon programmatically and save it as a BMP file without using external design tools.
 * 2. When creating dynamic graphics for a Windows desktop application that requires drawing custom polygonal shapes at runtime using Aspose.Imaging.
 * 3. When generating test images with specific geometric patterns to validate image‑processing algorithms or OCR pipelines.
 * 4. When producing printable assets such as badges or certificates that include a star motif and must be saved in a loss‑less BMP format.
 * 5. When automating the creation of decorative graphics for games or educational software where the star’s size and colors are calculated on the fly.
 */

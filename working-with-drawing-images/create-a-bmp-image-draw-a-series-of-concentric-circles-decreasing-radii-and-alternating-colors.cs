// HOW-TO: Create BMP with Concentric Colored Circles Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/concentric_circles.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var bmpOptions = new BmpOptions();
            bmpOptions.BitsPerPixel = 24;

            using (Image image = Image.Create(bmpOptions, 500, 500))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                int centerX = image.Width / 2;
                int centerY = image.Height / 2;
                int maxRadius = Math.Min(centerX, centerY) - 10;
                int step = 20;
                bool toggle = false;

                for (int radius = maxRadius; radius > 0; radius -= step)
                {
                    Aspose.Imaging.Color color = toggle ? Aspose.Imaging.Color.Red : Aspose.Imaging.Color.Blue;
                    Pen pen = new Pen(color, 3);
                    Rectangle rect = new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2);
                    graphics.DrawEllipse(pen, rect);
                    toggle = !toggle;
                }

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
 * 1. When you need to generate a BMP file that visualizes radar range rings for a mapping application.
 * 2. When creating a simple test pattern of alternating red and blue circles to verify image rendering pipelines.
 * 3. When producing a background image with concentric circles for a UI theme or game level design.
 * 4. When programmatically drawing geometric shapes in a BMP to embed in reports or documentation.
 * 5. When automating the creation of placeholder graphics for print layouts that require 24‑bit BMP output.
 */

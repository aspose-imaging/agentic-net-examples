// HOW-TO: Create BMP With Filled Blue Ellipse And Red Outline In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Brushes;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output/output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (var image = Image.Create(bmpOptions, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                var ellipseRect = new Rectangle(20, 20, 160, 120);

                using (var brush = new SolidBrush(Aspose.Imaging.Color.Blue))
                {
                    graphics.FillEllipse(brush, ellipseRect);
                }

                var pen = new Pen(Aspose.Imaging.Color.Red, 3);
                graphics.DrawEllipse(pen, ellipseRect);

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
 * 1. When you need to generate a simple BMP icon for a Windows desktop app that contains a solid blue ellipse with a red border.
 * 2. When creating test images for unit‑testing image‑processing routines that require both fill and stroke information in a bitmap.
 * 3. When producing a placeholder graphic for a report or PDF where a colored ellipse with a contrasting outline is needed in BMP format.
 * 4. When dynamically generating game assets such as a health‑meter background that uses a filled ellipse and an outline for visual emphasis.
 * 5. When exporting a custom badge or logo to BMP for legacy systems that only support uncompressed bitmap files.
 */

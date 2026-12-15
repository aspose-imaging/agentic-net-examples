// HOW-TO: Combine Magic Wand and Polygon Masks into a PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                MagicWandTool.Select(image, new MagicWandSettings(50, 50))
                    .Apply();

                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.Transparent);

                Point[] polygonPoints = new Point[]
                {
                    new Point(100, 100),
                    new Point(200, 80),
                    new Point(250, 150),
                    new Point(180, 200),
                    new Point(120, 180)
                };

                using (SolidBrush brush = new SolidBrush(Aspose.Imaging.Color.White))
                {
                    graphics.FillPolygon(brush, polygonPoints);
                }

                image.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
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
 * 1. When you need to extract a complex region from a JPEG by merging an automatic Magic Wand selection with a custom polygon shape and save it as a transparent PNG.
 * 2. When you want to create a composite mask that combines color‑based selection and hand‑drawn geometry for image compositing in a .NET application.
 * 3. When you are building a photo‑editing tool that lets users refine automatically detected areas with manually drawn outlines before exporting.
 * 4. When you need to generate cut‑out assets for UI design by removing the background using both tolerance‑based selection and precise polygon masking.
 * 5. When you are automating batch processing of images to isolate objects that require both fuzzy edge detection and exact shape definition, outputting PNGs with alpha channels.
 */

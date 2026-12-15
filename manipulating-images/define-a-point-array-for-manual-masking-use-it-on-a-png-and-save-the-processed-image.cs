// HOW-TO: Apply Manual Polygon Mask to PNG Image Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output\\processed.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Define point array for manual mask
                PointF[] points = new PointF[]
                {
                    new PointF(10, 10),
                    new PointF(200, 10),
                    new PointF(200, 200),
                    new PointF(10, 200)
                };

                // Create manual mask using GraphicsPath
                GraphicsPath manualMask = new GraphicsPath();
                Figure figure = new Figure();
                figure.AddShape(new PolygonShape(points));
                manualMask.AddFigure(figure);

                // Prepare masking options
                var maskingOptions = new Aspose.Imaging.Masking.Options.MaskingOptions
                {
                    Method = Aspose.Imaging.Masking.Options.SegmentationMethod.Manual,
                    Args = new Aspose.Imaging.Masking.Options.ManualMaskingArgs { Mask = manualMask },
                    Decompose = false,
                    ExportOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new StreamSource(new MemoryStream())
                    }
                };

                // Perform masking
                Aspose.Imaging.Masking.ImageMasking masking = new Aspose.Imaging.Masking.ImageMasking(image);
                using (Aspose.Imaging.Masking.Result.MaskingResult results = masking.Decompose(maskingOptions))
                using (RasterImage foreground = (RasterImage)results[1].GetImage())
                {
                    foreground.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
                }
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
 * 1. When you need to hide or remove a specific rectangular region of a PNG by defining custom coordinates with a manual mask.
 * 2. When you want to create a transparent cut‑out in a logo using a polygon shape mask in a C# application.
 * 3. When you must batch‑process PNG files and apply the same manually defined polygon as an alpha mask across many images.
 * 4. When you are building a photo‑editing tool that lets users draw a shape to keep only that part of an image.
 * 5. When you need to export a PNG with truecolor and alpha channels after applying a custom manual mask for web graphics.
 */

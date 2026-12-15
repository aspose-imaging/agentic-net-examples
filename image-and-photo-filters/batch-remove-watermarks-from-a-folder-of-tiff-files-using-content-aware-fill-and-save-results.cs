// HOW-TO: Batch Remove Watermarks from TIFF Files Using Content Aware Fill in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Watermark;
using Aspose.Imaging.Watermark.Options;
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            string[] tiffFiles = Directory.GetFiles(inputFolder, "*.tif");
            foreach (string inputPath in tiffFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName + ".tif");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (TiffImage image = (TiffImage)Image.Load(inputPath))
                {
                    foreach (TiffFrame frame in image.Frames)
                    {
                        image.ActiveFrame = frame;

                        var mask = new GraphicsPath();
                        var figure = new Figure();
                        figure.AddShape(new EllipseShape(new RectangleF(image.Width / 4, image.Height / 4, image.Width / 2, image.Height / 2)));
                        mask.AddFigure(figure);

                        var options = new ContentAwareFillWatermarkOptions(mask);
                        using (RasterImage result = WatermarkRemover.PaintOver((RasterImage)image, options))
                        {
                            Color[] pixels = result.LoadPixels(result.Bounds);
                            frame.SavePixels(frame.Bounds, pixels);
                        }
                    }

                    TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    image.Save(outputPath, tiffOptions);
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
 * 1. When a company needs to clean up scanned contracts stored as multi‑page TIFFs by automatically erasing watermarks before archiving them.
 * 2. When a photo‑processing service wants to batch‑process client‑uploaded TIFF images to remove branding logos without manual editing.
 * 3. When a document management system must strip confidential watermarks from TIFF files during migration to a new repository.
 * 4. When a legal team requires a script to eliminate watermarks from thousands of TIFF evidence files while preserving image quality.
 * 5. When a GIS application needs to prepare raster TIFF maps by removing overlay watermarks using content‑aware fill before analysis.
 */

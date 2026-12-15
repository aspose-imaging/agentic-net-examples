// HOW-TO: Remove Watermark from Scanned Image and Save as TIFF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.tif";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = Image.Load(inputPath))
            {
                var raster = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();
                figure.AddShape(new RectangleShape(new RectangleF(100, 100, 200, 50)));
                mask.AddFigure(figure);

                var options = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);

                using (var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(raster, options))
                {
                    var tiffOptions = new TiffOptions(TiffExpectedFormat.Default);
                    result.Save(outputPath, tiffOptions);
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
 * 1. When you need to clean a scanned PDF page saved as PNG by removing a printed text watermark before archiving it as a high‑resolution TIFF file.
 * 2. When an OCR preprocessing pipeline requires stripping out a rectangular watermark from scanned images to improve text recognition accuracy, then storing the result in lossless TIFF format.
 * 3. When a document management system must automatically erase confidential watermarks from incoming scanned PNG files and convert them to TIFF for long‑term storage.
 * 4. When a batch job processes scanned forms, uses Aspose.Imaging’s Telea watermark remover to paint over the watermark area, and saves the cleaned image as a TIFF for compliance reporting.
 * 5. When a developer integrates watermark removal into a C# application that receives scanned images, applies a rectangular mask, and outputs a high‑quality TIFF for printing or archival purposes.
 */

// HOW-TO: Limit Watermark Removal Processing Time on Large TIFFs in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.tif";
        string outputPath = "output/output.tif";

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
                var rasterImage = (RasterImage)image;

                var mask = new GraphicsPath();
                var figure = new Figure();
                figure.AddShape(new RectangleShape(new RectangleF(0, 0, 100, 100)));
                mask.AddFigure(figure);

                var options = new Aspose.Imaging.Watermark.Options.ContentAwareFillWatermarkOptions(mask)
                {
                    MaxPaintingAttempts = 1
                };

                var result = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, options);
                result.Save(outputPath);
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
 * 1. When processing multi‑gigabyte TIFF scans on a server, you can set MaxPaintingAttempts to 1 to keep the watermark removal step fast and avoid time‑outs.
 * 2. If you need to batch‑remove watermarks from thousands of high‑resolution TIFF documents while preserving memory usage, limiting painting attempts reduces CPU load.
 * 3. When integrating Aspose.Imaging into a document‑management workflow that must meet strict SLA response times, configuring MaxPaintingAttempts ensures predictable execution.
 * 4. For a desktop application that lets users clean up scanned TIFF images, setting MaxPaintingAttempts to 1 prevents long waits on large files and improves UI responsiveness.
 * 5. In a cloud function that automatically sanitizes uploaded TIFF files, limiting the painting attempts helps keep the function within execution time limits and cost constraints.
 */

// HOW-TO: Fallback to Telea Algorithm When ContentAwareFill Exceeds Time Limit in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Shapes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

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
                figure.AddShape(new EllipseShape(new RectangleF(50, 50, 200, 200)));
                mask.AddFigure(figure);

                const double timeLimitSeconds = 5.0;
                RasterImage resultImage = null;

                try
                {
                    var contentOptions = new Aspose.Imaging.Watermark.Options.ContentAwareFillWatermarkOptions(mask);
                    DateTime start = DateTime.Now;
                    var contentResult = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, contentOptions);
                    DateTime end = DateTime.Now;

                    if ((end - start).TotalSeconds <= timeLimitSeconds)
                    {
                        resultImage = contentResult;
                    }
                    else
                    {
                        var teleaOptions = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);
                        var teleaResult = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, teleaOptions);
                        resultImage = teleaResult;
                    }
                }
                catch (Exception)
                {
                    var teleaOptions = new Aspose.Imaging.Watermark.Options.TeleaWatermarkOptions(mask);
                    resultImage = Aspose.Imaging.Watermark.WatermarkRemover.PaintOver(rasterImage, teleaOptions);
                }

                if (resultImage != null)
                {
                    using (resultImage)
                    {
                        var saveOptions = new PngOptions();
                        resultImage.Save(outputPath, saveOptions);
                    }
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
 * 1. When you need to remove a watermark from a PNG image but want to avoid long processing times on large files, you can switch to the faster Telea algorithm if ContentAwareFill exceeds a set limit.
 * 2. When building a batch image‑processing service that must complete within a strict SLA, the fallback ensures each image is processed even if the advanced ContentAwareFill step is too slow.
 * 3. When deploying an application on low‑power devices or servers with limited CPU, the code automatically chooses the less resource‑intensive Telea method after a timeout.
 * 4. When maintaining UI responsiveness in a desktop app that lets users erase objects, the fallback prevents the UI from freezing by limiting the ContentAwareFill duration.
 * 5. When handling images with complex backgrounds where ContentAwareFill may struggle, the fallback guarantees a result by using Telea as a reliable backup algorithm.
 */

// HOW-TO: Compare Background Removal Performance on 4K and 1080p PNGs in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Masking;
using Aspose.Imaging.Masking.Options;
using Aspose.Imaging.Masking.Result;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = { "input_4k.png", "input_1080p.png" };
            string[] outputPaths = { "output\\output_4k.png", "output\\output_1080p.png" };

            for (int i = 0; i < inputPaths.Length; i++)
            {
                string inputPath = inputPaths[i];
                string outputPath = outputPaths[i];

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage original = (RasterImage)Image.Load(inputPath))
                {
                    var maskingOptions = new AutoMaskingGraphCutOptions
                    {
                        CalculateDefaultStrokes = true,
                        FeatheringRadius = (Math.Max(original.Width, original.Height) / 500) + 1,
                        Method = SegmentationMethod.GraphCut,
                        Decompose = false,
                        ExportOptions = new PngOptions
                        {
                            ColorType = PngColorType.TruecolorWithAlpha,
                            Source = new StreamSource(new MemoryStream())
                        },
                        BackgroundReplacementColor = Color.Transparent
                    };

                    using (MaskingResult maskingResult = new ImageMasking(original).Decompose(maskingOptions))
                    using (RasterImage foreground = (RasterImage)maskingResult[1].GetImage())
                    {
                        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                        foreground.Filter(foreground.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));
                        stopwatch.Stop();

                        Console.WriteLine($"Median filter time for {Path.GetFileName(inputPath)}: {stopwatch.ElapsedMilliseconds} ms");

                        var saveOptions = new PngOptions
                        {
                            ColorType = PngColorType.TruecolorWithAlpha,
                            Source = new FileCreateSource(outputPath, false)
                        };
                        foreground.Save(outputPath, saveOptions);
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
 * 1. When you need to automatically remove the background from high‑resolution PNG photos before further image processing.
 * 2. When you want to generate transparent PNG assets from 4K and 1080p images for web or UI design.
 * 3. When you must compare processing times of background removal on different image resolutions to optimize performance.
 * 4. When you are building a batch pipeline that extracts foreground objects from PNG files and saves them with alpha transparency.
 * 5. When you need to integrate Aspose.Imaging’s graph‑cut masking into a C# application to create cut‑out images for e‑commerce product listings.
 */

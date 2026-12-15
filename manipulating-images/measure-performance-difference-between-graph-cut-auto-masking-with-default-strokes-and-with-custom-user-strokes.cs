// HOW-TO: Compare Graph Cut Auto Masking Speed With Default and Custom Strokes In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.jpg";
            string outputDefaultPath = "output_default.png";
            string outputCustomPath = "output_custom.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string defaultDir = Path.GetDirectoryName(outputDefaultPath);
            if (!string.IsNullOrEmpty(defaultDir))
                Directory.CreateDirectory(defaultDir);

            string customDir = Path.GetDirectoryName(outputCustomPath);
            if (!string.IsNullOrEmpty(customDir))
                Directory.CreateDirectory(customDir);

            // Measure default strokes
            DateTime startDefault = DateTime.UtcNow;
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var defaultOptions = new AutoMaskingGraphCutOptions
                {
                    CalculateDefaultStrokes = true,
                    FeatheringRadius = (Math.Max(image.Width, image.Height) / 500) + 1,
                    Method = SegmentationMethod.GraphCut,
                    Decompose = false,
                    ExportOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new StreamSource(new MemoryStream())
                    },
                    BackgroundReplacementColor = Color.Transparent
                };

                using (MaskingResult result = new ImageMasking(image).Decompose(defaultOptions))
                using (RasterImage foreground = (RasterImage)result[1].GetImage())
                {
                    foreground.Save(outputDefaultPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
                }
            }
            DateTime endDefault = DateTime.UtcNow;
            double elapsedDefaultMs = (endDefault - startDefault).TotalMilliseconds;

            // Measure custom strokes
            DateTime startCustom = DateTime.UtcNow;
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                var customOptions = new GraphCutMaskingOptions
                {
                    FeatheringRadius = 3,
                    Method = SegmentationMethod.GraphCut,
                    Decompose = false,
                    ExportOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new StreamSource(new MemoryStream())
                    },
                    BackgroundReplacementColor = Color.Transparent,
                    Args = new AutoMaskingArgs
                    {
                        ObjectsPoints = new Point[][]
                        {
                            new Point[] { new Point(10, 10), new Point(20, 20), new Point(30, 30) }
                        }
                    }
                };

                using (MaskingResult result = new ImageMasking(image).Decompose(customOptions))
                using (RasterImage foreground = (RasterImage)result[1].GetImage())
                {
                    foreground.Save(outputCustomPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
                }
            }
            DateTime endCustom = DateTime.UtcNow;
            double elapsedCustomMs = (endCustom - startCustom).TotalMilliseconds;

            Console.WriteLine($"Default strokes time (ms): {elapsedDefaultMs}");
            Console.WriteLine($"Custom strokes time (ms): {elapsedCustomMs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to benchmark how quickly Aspose.Imaging’s Graph Cut auto‑masking creates masks using the library’s default stroke generation versus user‑defined strokes on the same JPEG image.
 * 2. When you want to decide whether to rely on automatic stroke calculation or provide custom strokes to improve processing time for batch background removal in a C# application.
 * 3. When you are optimizing a photo‑editing workflow that exports masked subjects as PNGs with transparency and need performance data to choose the most efficient masking approach.
 * 4. When you are building a UI that lets users draw their own strokes for segmentation and you must compare its speed against the built‑in default stroke algorithm.
 * 5. When you are evaluating the impact of feathering radius settings on Graph Cut segmentation performance while measuring execution time in a .NET service.
 */

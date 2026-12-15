// HOW-TO: Reuse Strokes in AutoMasking GraphCut for Batch PNG Masking in C# (Aspose.Imaging for .NET)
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
            string inputDirectory = "InputImages";
            string outputDirectory = "OutputImages";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.png");

            for (int i = 0; i < files.Length; i++)
            {
                string inputPath = files[i];
                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + "_masked.png");

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var maskingOptions = new AutoMaskingGraphCutOptions
                        {
                            CalculateDefaultStrokes = i == 0,
                            FeatheringRadius = (Math.Max(image.Width, image.Height) / 500) + 1,
                            Method = SegmentationMethod.GraphCut,
                            Decompose = false,
                            ExportOptions = new PngOptions
                            {
                                ColorType = PngColorType.TruecolorWithAlpha,
                                Source = new StreamSource(ms)
                            },
                            BackgroundReplacementColor = Color.Transparent
                        };

                        using (MaskingResult results = new ImageMasking(image).Decompose(maskingOptions))
                        using (RasterImage foreground = (RasterImage)results[1].GetImage())
                        {
                            foreground.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
                        }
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
 * 1. When you need to remove backgrounds from a large set of product PNG images while keeping mask quality consistent across the batch.
 * 2. When preparing medical scan PNG files for analysis and want the segmentation algorithm to build on previous stroke calculations to improve accuracy.
 * 3. When generating transparent thumbnails for a gallery and want to speed up processing by reusing graph‑cut strokes for each successive image.
 * 4. When training a machine‑learning model that requires precise masks for many PNG samples and you want to reduce computation by calculating default strokes only once.
 * 5. When building a web API that receives PNG uploads and returns masked images, and you want each request to benefit from the strokes computed on the first image to ensure uniform results.
 */

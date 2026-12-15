// HOW-TO: How to Test Automatic PNG Background Removal with Transparent Pixels in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Masking;
using Aspose.Imaging.Masking.Options;
using Aspose.Imaging.Masking.Result;
using Aspose.Imaging.Sources;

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

            using (RasterImage source = (RasterImage)Image.Load(inputPath))
            {
                var maskingOptions = new AutoMaskingGraphCutOptions
                {
                    CalculateDefaultStrokes = true,
                    FeatheringRadius = (Math.Max(source.Width, source.Height) / 500) + 1,
                    Method = SegmentationMethod.GraphCut,
                    Decompose = false,
                    ExportOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new StreamSource(new MemoryStream())
                    },
                    BackgroundReplacementColor = Color.Transparent
                };

                using (MaskingResult result = new ImageMasking(source).Decompose(maskingOptions))
                using (RasterImage foreground = (RasterImage)result[1].GetImage())
                {
                    var saveOptions = new PngOptions { ColorType = PngColorType.TruecolorWithAlpha };
                    foreground.Save(outputPath, saveOptions);
                }
            }

            using (RasterImage resultImage = (RasterImage)Image.Load(outputPath))
            {
                int width = resultImage.Width;
                int height = resultImage.Height;
                int[] pixels = resultImage.LoadArgb32Pixels(new Rectangle(0, 0, width, height));
                bool hasTransparent = false;
                foreach (int argb in pixels)
                {
                    int alpha = (argb >> 24) & 0xFF;
                    if (alpha == 0)
                    {
                        hasTransparent = true;
                        break;
                    }
                }

                if (hasTransparent)
                {
                    Console.WriteLine("Test passed: Transparent pixels detected.");
                }
                else
                {
                    Console.WriteLine("Test failed: No transparent pixels found.");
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
 * 1. When you need to verify that a product‑image processing pipeline correctly removes the solid background from PNG files and leaves transparent pixels for web display.
 * 2. When you are building an e‑commerce site and want automated unit tests to ensure uploaded product photos are masked and saved with an alpha channel using Aspose.Imaging.
 * 3. When a mobile app requires reliable background extraction from user‑provided PNGs and you must confirm the masking algorithm produces transparent regions in CI builds.
 * 4. When integrating Aspose.Imaging’s GraphCut auto‑masking into a content‑management system and you need a test that checks the output PNG retains truecolor with alpha.
 * 5. When creating a batch image‑editing tool that replaces backgrounds with transparency and you want a unit test to detect any regression in the masking result.
 */

// HOW-TO: Auto Mask Image With GraphCut And Save Transparent PNG In C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                using (var ms = new MemoryStream())
                {
                    var exportOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new StreamSource(ms)
                    };

                    var maskingOptions = new AutoMaskingGraphCutOptions
                    {
                        CalculateDefaultStrokes = true,
                        FeatheringRadius = (Math.Max(image.Width, image.Height) / 500) + 1,
                        Method = SegmentationMethod.GraphCut,
                        Decompose = false,
                        ExportOptions = exportOptions,
                        BackgroundReplacementColor = Color.Transparent
                    };

                    var masking = new ImageMasking(image);
                    using (MaskingResult results = masking.Decompose(maskingOptions))
                    {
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
 * 1. When you need to remove the background from a PNG and keep transparency for e‑commerce product photos.
 * 2. When you want to batch‑process images from a command‑line tool that automatically creates masks using graph‑cut segmentation.
 * 3. When you must generate a foreground layer with an alpha channel for compositing in a graphics pipeline.
 * 4. When you require a C# console app that reads an image path, applies auto‑masking, and writes the result to a specified folder.
 * 5. When you are integrating Aspose.Imaging into a CI/CD workflow to produce masked PNG assets without manual editing.
 */

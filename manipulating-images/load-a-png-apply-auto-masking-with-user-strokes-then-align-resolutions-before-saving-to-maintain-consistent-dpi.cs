// HOW-TO: Auto Mask PNG With User Strokes And Preserve DPI In C# (Aspose.Imaging for .NET)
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
        string inputPath = "Input/input.png";
        string outputPath = "Output/masked_aligned.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                double originalHRes = image.HorizontalResolution;
                double originalVRes = image.VerticalResolution;

                var points = new Point[]
                {
                    new Point(10, 10),
                    new Point(100, 10),
                    new Point(100, 100),
                    new Point(10, 100)
                };
                var objectsPoints = new Point[][] { points };

                var autoMaskingArgs = new AutoMaskingArgs
                {
                    ObjectsPoints = objectsPoints
                };

                var exportOptions = new PngOptions
                {
                    ColorType = PngColorType.TruecolorWithAlpha,
                    Source = new StreamSource(new MemoryStream())
                };

                var maskingOptions = new GraphCutMaskingOptions
                {
                    FeatheringRadius = 3,
                    Method = SegmentationMethod.GraphCut,
                    Decompose = false,
                    ExportOptions = exportOptions,
                    BackgroundReplacementColor = Color.Transparent,
                    Args = autoMaskingArgs
                };

                ImageMasking masking = new ImageMasking(image);
                using (MaskingResult results = masking.Decompose(maskingOptions))
                using (RasterImage foreground = (RasterImage)results[1].GetImage())
                {
                    foreground.HorizontalResolution = originalHRes;
                    foreground.VerticalResolution = originalVRes;

                    var saveOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new FileCreateSource(outputPath, false)
                    };
                    foreground.Save(outputPath, saveOptions);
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
 * 1. When you need to remove the background of a PNG using custom stroke points while keeping the original image resolution for high‑quality printing.
 * 2. When you want to generate a transparent PNG mask based on user‑drawn outlines and ensure the output DPI matches the source for consistent layout.
 * 3. When integrating an image editing tool that lets users select objects with a polygon and you must export the result without altering the image’s horizontal and vertical resolution.
 * 4. When automating batch processing of product photos where each image requires auto‑masking and the final files must retain the same DPI for e‑commerce platforms.
 * 5. When creating a GIS map overlay where the masked PNG must align pixel‑for‑pixel with other layers that rely on the original resolution.
 */

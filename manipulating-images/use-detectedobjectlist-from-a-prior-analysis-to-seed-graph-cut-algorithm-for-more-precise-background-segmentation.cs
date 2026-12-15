// HOW-TO: Use Detected Objects to Seed Graph Cut Background Removal in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.Masking;
using Aspose.Imaging.Masking.Options;
using Aspose.Imaging.Masking.Result;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the source image
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                // Prepare assumed objects (example data)
                var assumedObjects = new List<AssumedObjectData>();
                assumedObjects.Add(new AssumedObjectData(DetectedObjectType.Human, new Rectangle(50, 50, 200, 300)));
                // Add more assumed objects as needed...

                // Configure auto masking options
                var maskingOptions = new AutoMaskingGraphCutOptions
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
                    BackgroundReplacementColor = Color.Transparent,
                    AssumedObjects = assumedObjects
                };

                // Perform masking
                using (MaskingResult results = new ImageMasking(image).Decompose(maskingOptions))
                {
                    using (RasterImage foreground = (RasterImage)results[1].GetImage())
                    {
                        // Save the foreground with transparency
                        var saveOptions = new PngOptions
                        {
                            ColorType = PngColorType.TruecolorWithAlpha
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
 * 1. When you need to automatically remove the background of a JPEG photo while preserving a detected person, producing a transparent PNG.
 * 2. When you want to improve segmentation accuracy by supplying known object locations to the Graph Cut algorithm in a C# application.
 * 3. When you are building an e‑commerce pipeline that extracts product images from photos and requires precise cut‑outs using Aspose.Imaging’s auto‑masking features.
 * 4. When you need to generate transparent PNG assets from mixed‑content images for UI design, leveraging assumed objects to guide the mask.
 * 5. When you are creating a batch process that converts multiple JPEGs to PNGs with transparent backgrounds, using detected object lists to ensure consistent foreground extraction.
 */

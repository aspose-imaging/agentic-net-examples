// HOW-TO: Batch Auto‑Mask PNG Images With Graph Cut Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
            string inputDirectory = "Input";
            string outputDirectory = "Output";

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

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + "_masked.png");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    var centerPoint = new Point(image.Width / 2, image.Height / 2);
                    var argsMask = new AutoMaskingArgs
                    {
                        ObjectsPoints = new Point[][] { new Point[] { centerPoint } }
                    };

                    using (var ms = new MemoryStream())
                    {
                        var maskingOptions = new GraphCutMaskingOptions
                        {
                            FeatheringRadius = 3,
                            Method = SegmentationMethod.GraphCut,
                            Decompose = false,
                            ExportOptions = new PngOptions
                            {
                                ColorType = PngColorType.TruecolorWithAlpha,
                                Source = new StreamSource(ms)
                            },
                            BackgroundReplacementColor = Color.Transparent,
                            Args = argsMask
                        };

                        var masking = new ImageMasking(image);
                        using (MaskingResult results = masking.Decompose(maskingOptions))
                        {
                            using (RasterImage foreground = (RasterImage)results[1].GetImage())
                            {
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
 * 1. When you need to automatically remove backgrounds from a large set of PNG photos for e‑commerce product listings.
 * 2. When you want to apply consistent graph‑cut based masking to every PNG in a folder before uploading to a content management system.
 * 3. When you must generate masked versions of user‑uploaded PNG avatars in bulk for a social‑media platform.
 * 4. When you are preparing PNG assets for game development and need to isolate objects using predefined strokes automatically.
 * 5. When you have to create transparent PNG overlays from scanned images by batch processing them with Aspose.Imaging’s auto‑masking feature.
 */

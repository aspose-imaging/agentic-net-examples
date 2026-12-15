// HOW-TO: Generate Image Mask Report with Threshold and Feathering in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";
            string reportPath = Path.Combine(outputFolder, "report.txt");

            Directory.CreateDirectory(outputFolder);
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

            var reportLines = new List<string>();
            reportLines.Add("FileName,Threshold,Feathered");

            var imageFiles = Directory.GetFiles(inputFolder)
                .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase));

            foreach (var inputPath in imageFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                int threshold = 30;
                bool feathered = true;

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    int pointX = image.Width / 2;
                    int pointY = image.Height / 2;

                    var mask = MagicWandTool.Select(image, new MagicWandSettings(pointX, pointY) { Threshold = threshold });

                    if (feathered)
                    {
                        var featheredMask = mask.GetFeathered(new FeatheringSettings() { Size = 5 });
                        featheredMask.Apply();
                    }
                    else
                    {
                        mask.Apply();
                    }

                    var pngOptions = new PngOptions { ColorType = PngColorType.TruecolorWithAlpha };
                    image.Save(outputPath, pngOptions);
                }

                reportLines.Add($"{fileName},{threshold},{feathered}");
            }

            File.WriteAllLines(reportPath, reportLines);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑process PNG, JPG, or BMP files to create a mask using a magic wand tool and record each file’s threshold and feathering status.
 * 2. When you want to automatically generate a CSV‑style report that lists every processed image, the applied threshold value, and whether the mask was feathered.
 * 3. When you are building a preprocessing step for a computer‑vision pipeline that requires consistent threshold‑based masking across a folder of images.
 * 4. When you need to save the original images unchanged while producing masked copies in an output directory for later review.
 * 5. When you must ensure that missing input files are detected early and logged before any image manipulation occurs.
 */

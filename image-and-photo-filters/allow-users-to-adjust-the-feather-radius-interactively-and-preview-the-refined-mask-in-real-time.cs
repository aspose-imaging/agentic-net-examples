// HOW-TO: Interactively Adjust Feather Radius for Auto Masking and Preview in C# (Aspose.Imaging for .NET)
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
            string outputPath = "output.png";
            string previewPath = "preview.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(previewPath) ?? ".");

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                double featherRadius = 3;

                while (true)
                {
                    Console.Write("Enter feather radius (or 'q' to quit): ");
                    string line = Console.ReadLine();
                    if (line == null) break;
                    if (line.Trim().ToLower() == "q") break;

                    if (!double.TryParse(line, out featherRadius) || featherRadius <= 0)
                    {
                        Console.WriteLine("Invalid radius.");
                        continue;
                    }

                    AutoMaskingGraphCutOptions options = new AutoMaskingGraphCutOptions
                    {
                        CalculateDefaultStrokes = true,
                        FeatheringRadius = (int)featherRadius,
                        Method = SegmentationMethod.GraphCut,
                        Decompose = false,
                        ExportOptions = new PngOptions
                        {
                            ColorType = PngColorType.TruecolorWithAlpha,
                            Source = new StreamSource(new MemoryStream())
                        },
                        BackgroundReplacementColor = Color.Transparent
                    };

                    using (MaskingResult results = new ImageMasking(image).Decompose(options))
                    {
                        using (RasterImage foreground = (RasterImage)results[1].GetImage())
                        {
                            foreground.Save(previewPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
                        }
                    }

                    Console.WriteLine($"Preview saved to {previewPath} with radius {featherRadius}.");
                }

                AutoMaskingGraphCutOptions finalOptions = new AutoMaskingGraphCutOptions
                {
                    CalculateDefaultStrokes = true,
                    FeatheringRadius = (int)featherRadius,
                    Method = SegmentationMethod.GraphCut,
                    Decompose = false,
                    ExportOptions = new PngOptions
                    {
                        ColorType = PngColorType.TruecolorWithAlpha,
                        Source = new StreamSource(new MemoryStream())
                    },
                    BackgroundReplacementColor = Color.Transparent
                };

                using (MaskingResult finalResults = new ImageMasking(image).Decompose(finalOptions))
                {
                    using (RasterImage finalForeground = (RasterImage)finalResults[1].GetImage())
                    {
                        finalForeground.Save(outputPath, new PngOptions { ColorType = PngColorType.TruecolorWithAlpha });
                    }
                }

                Console.WriteLine($"Final image saved to {outputPath}.");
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
 * 1. When a developer needs to let users fine‑tune the feathering of a cut‑out mask and see the result instantly while processing JPEG images to PNG with transparency.
 * 2. When building a desktop tool that creates soft‑edged selections for photo editing by letting users input different feather radii and preview the mask before saving.
 * 3. When integrating Aspose.Imaging into an application that requires real‑time feedback on graph‑cut segmentation parameters for background removal.
 * 4. When automating batch processing but still offering a manual override to adjust the mask softness for challenging images.
 * 5. When developing a UI that lets non‑technical users experiment with mask feathering to achieve smoother edges on exported PNG assets.
 */

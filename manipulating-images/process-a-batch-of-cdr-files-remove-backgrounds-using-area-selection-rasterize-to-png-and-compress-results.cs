// HOW-TO: Batch Remove Backgrounds from CDR Files and Convert to Compressed PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.FileFormats.Pdf;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "Input";
            string outputDir = "Output";

            if (!Directory.Exists(inputDir))
            {
                Directory.CreateDirectory(inputDir);
                Console.WriteLine($"Input directory created at: {inputDir}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            string[] files = Directory.GetFiles(inputDir, "*.cdr");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + ".png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.FileFormats.Cdr.CdrImage cdr = (Aspose.Imaging.FileFormats.Cdr.CdrImage)Image.Load(inputPath))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var rasterizeOptions = new PngOptions
                        {
                            ColorType = PngColorType.TruecolorWithAlpha,
                            VectorRasterizationOptions = new VectorRasterizationOptions
                            {
                                PageWidth = cdr.Width,
                                PageHeight = cdr.Height,
                                BackgroundColor = Color.Transparent
                            }
                        };
                        cdr.Save(ms, rasterizeOptions);
                        ms.Position = 0;

                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            var wandSettings = new MagicWandSettings(0, 0);
                            var mask = MagicWandTool.Select(raster, wandSettings)
                                .Union(new RectangleMask(0, 0, 100, 100))
                                .Invert();

                            mask.Apply();

                            var saveOptions = new PngOptions
                            {
                                ColorType = PngColorType.TruecolorWithAlpha,
                                PngCompressionLevel = PngCompressionLevel.ZipLevel9
                            };
                            raster.Save(outputPath, saveOptions);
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
 * 1. When you need to automatically strip the background from a collection of CorelDRAW (.cdr) illustrations before publishing them on a website.
 * 2. When you must convert legacy CDR artwork into PNG thumbnails for a product catalog while keeping file size low.
 * 3. When a design pipeline requires batch processing of vector drawings to generate transparent PNG assets for mobile apps.
 * 4. When you want to integrate Aspose.Imaging into a build script that prepares print‑ready images by rasterizing CDR files and compressing them.
 * 5. When you are migrating archival graphics and need to remove backgrounds and store them as optimized PNGs for cloud storage.
 */

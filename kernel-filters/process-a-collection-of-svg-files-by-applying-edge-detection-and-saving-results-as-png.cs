// HOW-TO: Batch Convert SVG Files to PNG With Edge Detection In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "InputSvg";
            string outputDirectory = "OutputPng";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add SVG files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.svg");
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var tempPngOptions = new PngOptions();
                        image.Save(ms, tempPngOptions);
                        ms.Position = 0;

                        using (RasterImage raster = (RasterImage)Image.Load(ms))
                        {
                            double[,] customKernel = new double[,]
                            {
                                { -1, -1, -1 },
                                { -1,  8, -1 },
                                { -1, -1, -1 }
                            };
                            var filterOptions = new ConvolutionFilterOptions(customKernel);
                            raster.Filter(raster.Bounds, filterOptions);

                            string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".png");
                            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                            var outOptions = new PngOptions
                            {
                                Source = new FileCreateSource(outputPath, false)
                            };
                            raster.Save(outputPath, outOptions);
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
 * 1. When you need to automatically rasterize a folder of SVG icons and highlight their outlines for use in a UI, you can batch‑process them with edge detection and save as PNG.
 * 2. When generating printable schematics from vector drawings, applying a convolution filter to emphasize edges before exporting to PNG ensures clear line definition.
 * 3. When preparing SVG logos for web thumbnails that require a stylized edge‑enhanced look, this code converts and applies the filter in one pass.
 * 4. When building a server‑side service that receives SVG uploads and must return PNG previews with emphasized contours, the example shows how to do it efficiently in C#.
 * 5. When creating a dataset of edge‑detected PNG images from a collection of SVG diagrams for machine‑learning training, this batch conversion automates the process.
 */

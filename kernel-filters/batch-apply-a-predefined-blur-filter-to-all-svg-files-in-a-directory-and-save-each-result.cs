// HOW-TO: Batch Apply Gaussian Blur to SVG Files and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDir = "input_svgs";
            string outputDir = "output_svgs";

            Directory.CreateDirectory(outputDir);

            foreach (string file in Directory.GetFiles(inputDir, "*.svg"))
            {
                string inputPath = file;
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputFileName = Path.GetFileNameWithoutExtension(file) + ".png";
                string outputPath = Path.Combine(outputDir, outputFileName);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
                {
                    SvgImage svgImage = (SvgImage)image;

                    using (var memoryStream = new MemoryStream())
                    {
                        svgImage.Save(memoryStream, new PngOptions());
                        memoryStream.Position = 0;

                        using (Aspose.Imaging.RasterImage rasterImage = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(memoryStream))
                        {
                            var blurOptions = new GaussianBlurFilterOptions();
                            blurOptions.Radius = 5;
                            blurOptions.Sigma = 1.0;

                            rasterImage.Filter(rasterImage.Bounds, blurOptions);
                            rasterImage.Save(outputPath, new PngOptions());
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
 * 1. When you need to automatically blur vector icons in a folder before converting them to PNG for use in a UI mockup.
 * 2. When you want to preprocess a large collection of SVG illustrations with a Gaussian blur to create background assets for a web page.
 * 3. When you must generate blurred PNG thumbnails from SVG diagrams for faster loading in a mobile app.
 * 4. When you are building a CI pipeline that applies a consistent blur effect to all SVG logos before publishing them as PNG assets.
 * 5. When you need to batch‑convert SVG graphics to PNG while applying a specific radius and sigma blur for a print‑ready catalog.
 */

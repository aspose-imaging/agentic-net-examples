// HOW-TO: Batch Apply Motion Blur to SVGs and Create PNG Thumbnails in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";
            string thumbnailDirectory = Path.Combine(outputDirectory, "Thumbnails");

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add SVG files and rerun.");
                return;
            }

            Directory.CreateDirectory(outputDirectory);
            Directory.CreateDirectory(thumbnailDirectory);

            string[] svgFiles = Directory.GetFiles(inputDirectory, "*.svg");
            foreach (string inputPath in svgFiles)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                using (Aspose.Imaging.Image svgImage = Aspose.Imaging.Image.Load(inputPath))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        var pngOptions = new PngOptions
                        {
                            VectorRasterizationOptions = new SvgRasterizationOptions()
                        };
                        svgImage.Save(memoryStream, pngOptions);
                        memoryStream.Position = 0;

                        using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(memoryStream))
                        {
                            var kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(3, 0);
                            var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                            raster.Filter(raster.Bounds, filterOptions);

                            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                            string blurredPath = Path.Combine(outputDirectory, fileNameWithoutExt + "_blur.png");
                            Directory.CreateDirectory(Path.GetDirectoryName(blurredPath));
                            raster.Save(blurredPath, new PngOptions());

                            using (Aspose.Imaging.RasterImage thumb = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(blurredPath))
                            {
                                thumb.Resize(150, 150);
                                string thumbPath = Path.Combine(thumbnailDirectory, fileNameWithoutExt + "_thumb.png");
                                Directory.CreateDirectory(Path.GetDirectoryName(thumbPath));
                                thumb.Save(thumbPath, new PngOptions());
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
 * 1. When you need to automatically add a subtle motion‑blur effect to a collection of SVG icons before publishing them on a website.
 * 2. When you must generate low‑resolution PNG previews of blurred SVG graphics for a design‑review portal.
 * 3. When a build pipeline should process all SVG assets, apply a consistent blur filter, and store the results alongside thumbnail versions for quick browsing.
 * 4. When you want to create thumbnail images of vector illustrations after applying a specific blur kernel to simulate motion in a mobile app’s asset library.
 * 5. When a content management system requires batch conversion of SVG files to blurred PNG thumbnails for faster loading in a gallery view.
 */

// HOW-TO: Batch Convert SVG to PNG with Motion Blur in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputDirectory = Path.Combine(baseDir, "Input");
            string outputDirectory = Path.Combine(baseDir, "Output");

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

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string filePath in files)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    return;
                }

                if (!string.Equals(Path.GetExtension(filePath), ".svg", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string outputFileName = Path.GetFileNameWithoutExtension(filePath) + ".png";
                string outputPath = Path.Combine(outputDirectory, outputFileName);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image svgImage = Image.Load(filePath))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        using (var pngOptions = new PngOptions())
                        {
                            svgImage.Save(memoryStream, pngOptions);
                        }

                        memoryStream.Position = 0;

                        using (RasterImage raster = (RasterImage)Image.Load(memoryStream))
                        {
                            double[,] kernel = ConvolutionFilter.GetBlurMotion(8, 60);
                            var filterOptions = new ConvolutionFilterOptions(kernel);
                            raster.Filter(raster.Bounds, filterOptions);

                            using (var pngOptions = new PngOptions())
                            {
                                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to generate blurred PNG thumbnails from a collection of SVG icons for a web gallery.
 * 2. When an e‑commerce platform requires stylized product illustrations by converting SVG assets to PNG with a uniform motion‑blur effect.
 * 3. When a game developer wants to pre‑process vector sprites into raster images with motion blur for faster runtime rendering.
 * 4. When a marketing team automates the creation of promotional banners by applying a consistent blur to SVG logos before saving them as PNG.
 * 5. When a reporting tool converts SVG charts into PNG images with motion blur to match a visual theme across all generated PDFs.
 */

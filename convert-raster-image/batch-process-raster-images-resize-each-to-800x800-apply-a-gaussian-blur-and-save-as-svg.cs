// HOW-TO: Batch Resize Images to 800x800, Apply Gaussian Blur and Export as SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-10
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        string inputDir = "Input";
        string outputDir = "Output";

        try
        {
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

            string[] files = Directory.GetFiles(inputDir);
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDir, fileName + ".svg");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage raster = (RasterImage)Image.Load(inputPath))
                {
                    if (!raster.IsCached) raster.CacheData();

                    raster.Resize(800, 800, ResizeType.NearestNeighbourResample);

                    var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions();

                    raster.Filter(raster.Bounds, blurOptions);

                    var svgOptions = new SvgOptions
                    {
                        VectorRasterizationOptions = new SvgRasterizationOptions
                        {
                            PageWidth = 800,
                            PageHeight = 800,
                            BackgroundColor = Color.White
                        }
                    };

                    raster.Save(outputPath, svgOptions);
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
 * 1. When you need to automatically convert a folder of JPEG or PNG photos into 800 × 800 SVG graphics with a soft blur for web thumbnails.
 * 2. When a marketing team requires bulk preparation of product images, resizing them uniformly and adding a Gaussian blur before embedding them in scalable SVG icons.
 * 3. When an e‑learning platform must preprocess scanned lecture slides, scaling each slide to a fixed size, applying a blur to reduce noise, and saving them as SVG for responsive display.
 * 4. When a desktop application has to generate vector‑ready assets from a collection of raster screenshots, ensuring consistent dimensions and a subtle blur effect.
 * 5. When a CI/CD pipeline needs to transform image assets during build, resizing, blurring, and converting them to SVG to keep the repository size low and maintain quality.
 */

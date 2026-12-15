// HOW-TO: Measure Execution Time of Median and Wiener Filters on PNG Images in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input image paths
            string[] inputPaths = { "input1.png", "input2.png" };
            // Hardcoded output directory
            string outputDir = "output";

            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);

            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                // Apply Median Filter
                string medianOutputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + "_median.png");
                Directory.CreateDirectory(Path.GetDirectoryName(medianOutputPath));
                using (Image img = Image.Load(inputPath))
                {
                    var raster = (RasterImage)img;
                    var sw = new System.Diagnostics.Stopwatch();
                    sw.Start();
                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));
                    sw.Stop();
                    Console.WriteLine($"Median filter applied to {inputPath} in {sw.ElapsedMilliseconds} ms");
                    var pngOptions = new PngOptions();
                    raster.Save(medianOutputPath, pngOptions);
                }

                // Apply Gauss Wiener Filter
                string wienerOutputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + "_wiener.png");
                Directory.CreateDirectory(Path.GetDirectoryName(wienerOutputPath));
                using (Image img = Image.Load(inputPath))
                {
                    var raster = (RasterImage)img;
                    var sw = new System.Diagnostics.Stopwatch();
                    sw.Start();
                    raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussWienerFilterOptions(3, 1.0));
                    sw.Stop();
                    Console.WriteLine($"Gauss Wiener filter applied to {inputPath} in {sw.ElapsedMilliseconds} ms");
                    var pngOptions = new PngOptions();
                    raster.Save(wienerOutputPath, pngOptions);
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
 * 1. When you need to benchmark how long a median filter takes on a set of PNG files in a C# application.
 * 2. When you want to log processing time for a Gauss‑Wiener filter to optimize image‑enhancement pipelines.
 * 3. When you must generate filtered versions of multiple images and compare their performance for quality‑vs‑speed decisions.
 * 4. When you are building a batch image‑processing tool that records per‑filter durations for reporting or SLA monitoring.
 * 5. When you need to ensure that image‑filter operations meet timing requirements before deploying to a production .NET service.
 */

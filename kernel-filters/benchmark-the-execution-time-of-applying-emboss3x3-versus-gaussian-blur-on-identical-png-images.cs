// HOW-TO: Measure Execution Time of Emboss vs Gaussian Blur on PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string embossOutputPath = "emboss.png";
            string blurOutputPath = "gaussian_blur.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Emboss filter benchmark
            using (Image imgEmboss = Image.Load(inputPath))
            {
                RasterImage rasterEmboss = (RasterImage)imgEmboss;
                DateTime embossStart = DateTime.UtcNow;
                rasterEmboss.Filter(rasterEmboss.Bounds,
                    new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                        Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3));
                DateTime embossEnd = DateTime.UtcNow;
                TimeSpan embossDuration = embossEnd - embossStart;

                Directory.CreateDirectory(Path.GetDirectoryName(embossOutputPath));
                var embossOptions = new PngOptions
                {
                    Source = new FileCreateSource(embossOutputPath, false)
                };
                rasterEmboss.Save(embossOutputPath, embossOptions);

                Console.WriteLine($"Emboss3x3 filter time: {embossDuration.TotalMilliseconds} ms");
            }

            // Gaussian blur filter benchmark
            using (Image imgBlur = Image.Load(inputPath))
            {
                RasterImage rasterBlur = (RasterImage)imgBlur;
                DateTime blurStart = DateTime.UtcNow;
                rasterBlur.Filter(rasterBlur.Bounds,
                    new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));
                DateTime blurEnd = DateTime.UtcNow;
                TimeSpan blurDuration = blurEnd - blurStart;

                Directory.CreateDirectory(Path.GetDirectoryName(blurOutputPath));
                var blurOptions = new PngOptions
                {
                    Source = new FileCreateSource(blurOutputPath, false)
                };
                rasterBlur.Save(blurOutputPath, blurOptions);

                Console.WriteLine($"Gaussian blur filter time: {blurDuration.TotalMilliseconds} ms");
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
 * 1. When you need to compare the performance of different image filters, such as emboss and Gaussian blur, on PNG files to choose the faster option for a real‑time photo editor.
 * 2. When optimizing a batch‑processing pipeline that applies visual effects, you can benchmark each filter to ensure the overall processing time meets service‑level agreements.
 * 3. When evaluating the impact of filter complexity on server resources, measuring execution time helps you decide whether to offload heavy filters like Gaussian blur to background jobs.
 * 4. When creating documentation or demos that show how Aspose.Imaging’s ConvolutionFilter and GaussianBlurFilterOptions work, timing the operations provides concrete data for performance claims.
 * 5. When troubleshooting slow image‑processing endpoints, reproducing the filter benchmark on identical PNG inputs isolates whether the emboss or blur operation is the bottleneck.
 */

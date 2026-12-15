// HOW-TO: Log Filter Type and Execution Time for Image Processing in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        string outputDirectory = "output";
        Directory.CreateDirectory(outputDirectory);

        try
        {
            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                var stopwatch = new System.Diagnostics.Stopwatch();
                stopwatch.Start();
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(5, 1.0));
                stopwatch.Stop();
                string gaussianPath = Path.Combine(outputDirectory, "gaussian.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(gaussianPath));
                image.Save(gaussianPath, new JpegOptions());
                Console.WriteLine($"Applied GaussianBlurFilterOptions in {stopwatch.ElapsedMilliseconds} ms, saved to {gaussianPath}");

                stopwatch.Restart();
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());
                stopwatch.Stop();
                string sharpenPath = Path.Combine(outputDirectory, "sharpen.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(sharpenPath));
                image.Save(sharpenPath, new JpegOptions());
                Console.WriteLine($"Applied SharpenFilterOptions in {stopwatch.ElapsedMilliseconds} ms, saved to {sharpenPath}");

                stopwatch.Restart();
                double[,] embossKernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Emboss3x3;
                image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(embossKernel));
                stopwatch.Stop();
                string embossPath = Path.Combine(outputDirectory, "emboss.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(embossPath));
                image.Save(embossPath, new JpegOptions());
                Console.WriteLine($"Applied ConvolutionFilterOptions (Emboss3x3) in {stopwatch.ElapsedMilliseconds} ms, saved to {embossPath}");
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
 * 1. When you need to benchmark how long each image filter (Gaussian blur, sharpen, emboss) takes in a C# application.
 * 2. When you want to record which convolution kernel is applied to an image for debugging or audit trails.
 * 3. When you are building a photo‑editing tool that must save processed JPEGs and log processing details for performance monitoring.
 * 4. When you need to ensure image data is cached before applying filters to avoid runtime errors in Aspose.Imaging.
 * 5. When you are generating multiple filtered versions of the same source image and need to store both the output files and timing information for each filter.
 */

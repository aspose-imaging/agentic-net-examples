// HOW-TO: Measure Image Brightness Before and After Custom Gaussian Blur in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output\\output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var image = Aspose.Imaging.Image.Load(inputPath))
            {
                var raster = (Aspose.Imaging.RasterImage)image;
                if (!raster.IsCached)
                    raster.CacheData();

                int[] pixelsBefore = raster.LoadArgb32Pixels(raster.Bounds);
                long totalBefore = 0;
                foreach (int pixel in pixelsBefore)
                {
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;
                    totalBefore += r + g + b;
                }
                double brightnessBefore = totalBefore / (double)(pixelsBefore.Length * 3);
                Console.WriteLine($"Brightness before: {brightnessBefore}");

                double[,] customKernel = new double[,]
                {
                    { 0.0625, 0.125,  0.0625 },
                    { 0.125,  0.25,   0.125  },
                    { 0.0625, 0.125,  0.0625 }
                };

                var filterOptions = new ConvolutionFilterOptions(customKernel);
                raster.Filter(raster.Bounds, filterOptions);

                int[] pixelsAfter = raster.LoadArgb32Pixels(raster.Bounds);
                long totalAfter = 0;
                foreach (int pixel in pixelsAfter)
                {
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;
                    totalAfter += r + g + b;
                }
                double brightnessAfter = totalAfter / (double)(pixelsAfter.Length * 3);
                Console.WriteLine($"Brightness after: {brightnessAfter}");

                var saveOptions = new JpegOptions();
                raster.Save(outputPath, saveOptions);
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
 * 1. When you need to verify that applying a Gaussian blur does not unintentionally darken or brighten a JPEG photo in an automated image‑processing pipeline.
 * 2. When you want to compare the average luminance of an image before and after a custom convolution filter for quality‑control in a photo‑editing application.
 * 3. When you are building a C# service that caches raster data, applies a custom kernel, and must log brightness changes for compliance reporting.
 * 4. When you need to ensure consistent visual appearance across filtered images by measuring and adjusting brightness after applying Aspose.Imaging’s ConvolutionFilterOptions.
 * 5. When you are debugging a custom image‑enhancement algorithm and need to output the before‑and‑after brightness values for PNG or BMP files.
 */

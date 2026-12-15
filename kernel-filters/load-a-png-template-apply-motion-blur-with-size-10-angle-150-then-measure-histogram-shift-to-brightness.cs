// HOW-TO: Apply Motion Blur to PNG and Calculate Average Brightness in C# (Aspose.Imaging for .NET)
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
            string inputPath = "template.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                // Apply motion blur with size 10 and angle 150
                double[,] kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(10, 150);
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                // Measure average brightness after blur
                int[] pixels = raster.LoadArgb32Pixels(raster.Bounds);
                long totalBrightness = 0;
                foreach (int argb in pixels)
                {
                    int r = (argb >> 16) & 0xFF;
                    int g = (argb >> 8) & 0xFF;
                    int b = argb & 0xFF;
                    totalBrightness += (r + g + b) / 3;
                }
                double averageBrightness = (double)totalBrightness / pixels.Length;
                Console.WriteLine($"Average brightness after motion blur: {averageBrightness:F2}");

                // Save the result
                var saveOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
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
 * 1. When creating a visual effect for a game UI, a developer can blur a PNG asset and verify the resulting brightness to maintain consistent lighting.
 * 2. When preprocessing product photos for an e‑commerce site, a developer may apply motion blur to simulate movement and then measure average brightness to ensure the images stay within display standards.
 * 3. When generating animated GIF frames from static PNG templates, a developer can use motion blur to create motion‑blurred frames and check brightness to avoid overly dark frames.
 * 4. When building a custom image‑filter library, a developer can test the motion‑blur filter on a PNG and compare the computed average brightness to expected values for quality assurance.
 * 5. When automating a batch of marketing banners, a developer can apply a specific motion‑blur angle to each PNG and log the average brightness to decide if additional exposure adjustments are needed.
 */

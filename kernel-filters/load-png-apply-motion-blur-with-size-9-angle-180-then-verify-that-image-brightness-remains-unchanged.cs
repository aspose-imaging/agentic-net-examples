// HOW-TO: Apply Motion Blur to PNG and Verify Brightness Consistency in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output\\blurred.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                int[] originalPixels = raster.LoadArgb32Pixels(raster.Bounds);
                double originalBrightnessSum = 0;
                foreach (int pixel in originalPixels)
                {
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;
                    originalBrightnessSum += (r + g + b) / 3.0;
                }
                double originalAvgBrightness = originalBrightnessSum / originalPixels.Length;

                double[,] kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(9, 180);
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                int[] newPixels = raster.LoadArgb32Pixels(raster.Bounds);
                double newBrightnessSum = 0;
                foreach (int pixel in newPixels)
                {
                    int r = (pixel >> 16) & 0xFF;
                    int g = (pixel >> 8) & 0xFF;
                    int b = pixel & 0xFF;
                    newBrightnessSum += (r + g + b) / 3.0;
                }
                double newAvgBrightness = newBrightnessSum / newPixels.Length;

                const double tolerance = 0.01;
                if (Math.Abs(originalAvgBrightness - newAvgBrightness) <= tolerance)
                {
                    Console.WriteLine("Brightness unchanged.");
                }
                else
                {
                    Console.WriteLine($"Brightness changed. Original: {originalAvgBrightness:F2}, New: {newAvgBrightness:F2}");
                }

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
 * 1. When you need to add a realistic motion‑blur effect to a PNG thumbnail while ensuring the overall brightness stays the same for UI consistency.
 * 2. When generating blurred background images for a web page and you must confirm that the blur does not unintentionally darken or brighten the picture.
 * 3. When creating automated image‑processing pipelines that apply a directional blur to product photos and need a quick brightness validation step before publishing.
 * 4. When testing a new convolution filter implementation in Aspose.Imaging and you want to compare pre‑ and post‑filter average luminance of PNG files.
 * 5. When building a C# desktop application that lets users preview motion blur on their PNG assets and requires a tolerance‑based brightness check to maintain visual fidelity.
 */

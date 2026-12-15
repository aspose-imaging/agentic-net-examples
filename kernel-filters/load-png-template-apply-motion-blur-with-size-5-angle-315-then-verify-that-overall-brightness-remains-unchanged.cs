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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "template.png";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                int[] beforePixels = raster.LoadArgb32Pixels(raster.Bounds);
                double beforeBrightness = ComputeAverageBrightness(beforePixels);

                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(ConvolutionFilter.GetBlurMotion(5, 315)));

                int[] afterPixels = raster.LoadArgb32Pixels(raster.Bounds);
                double afterBrightness = ComputeAverageBrightness(afterPixels);

                double diff = Math.Abs(beforeBrightness - afterBrightness);
                if (diff > 1.0)
                {
                    Console.WriteLine($"Warning: Brightness changed by {diff:F2} units.");
                }

                PngOptions options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, options);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    static double ComputeAverageBrightness(int[] pixels)
    {
        double sum = 0;
        foreach (int pixel in pixels)
        {
            int r = (pixel >> 16) & 0xFF;
            int g = (pixel >> 8) & 0xFF;
            int b = pixel & 0xFF;
            sum += (r + g + b) / 3.0;
        }
        return sum / pixels.Length;
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to add a directional motion blur effect to a PNG template while ensuring the overall image brightness does not shift, this code demonstrates how to do it in C# with Aspose.Imaging.
 * 2. When generating marketing assets that require a subtle motion blur on product images but must retain consistent lighting for brand guidelines, the example shows how to apply the blur and compare average brightness.
 * 3. When building an automated image‑processing pipeline that validates visual quality after applying filters, the code illustrates loading a PNG, applying a 5‑pixel, 315‑degree motion blur, and checking brightness deviation.
 * 4. When creating game UI elements where a motion‑blur overlay is needed without darkening the background, this snippet provides a way to apply the effect and confirm brightness stays within an acceptable range.
 * 5. When performing batch processing of PNG icons to add a motion‑blur style while preserving accessibility‑related luminance levels, the example shows how to compute and compare average brightness before and after the filter.
 */

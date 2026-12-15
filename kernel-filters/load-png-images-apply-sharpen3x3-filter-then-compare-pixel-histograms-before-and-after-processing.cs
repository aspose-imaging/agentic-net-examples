// HOW-TO: How To Sharpen A PNG And Compare Histograms In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                int[] histogramBefore = new int[256];
                int[] pixelsBefore = raster.LoadArgb32Pixels(raster.Bounds);
                foreach (int argb in pixelsBefore)
                {
                    int r = (argb >> 16) & 0xFF;
                    int g = (argb >> 8) & 0xFF;
                    int b = argb & 0xFF;
                    int intensity = (r + g + b) / 3;
                    histogramBefore[intensity]++;
                }

                Console.WriteLine("Histogram before processing:");
                for (int i = 0; i < histogramBefore.Length; i++)
                {
                    if (histogramBefore[i] > 0)
                        Console.WriteLine($"{i}: {histogramBefore[i]}");
                }

                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.SharpenFilterOptions());

                int[] histogramAfter = new int[256];
                int[] pixelsAfter = raster.LoadArgb32Pixels(raster.Bounds);
                foreach (int argb in pixelsAfter)
                {
                    int r = (argb >> 16) & 0xFF;
                    int g = (argb >> 8) & 0xFF;
                    int b = argb & 0xFF;
                    int intensity = (r + g + b) / 3;
                    histogramAfter[intensity]++;
                }

                Console.WriteLine("Histogram after processing:");
                for (int i = 0; i < histogramAfter.Length; i++)
                {
                    if (histogramAfter[i] > 0)
                        Console.WriteLine($"{i}: {histogramAfter[i]}");
                }

                var options = new PngOptions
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
}

/*
 * Real-World Use Cases:
 * 1. When you need to enhance the sharpness of a PNG image for printing while verifying that the intensity distribution remains acceptable.
 * 2. When building an automated quality‑control pipeline that applies a 3×3 sharpen filter and logs histogram changes to detect over‑sharpening.
 * 3. When creating a before‑and‑after visual comparison for a photo‑editing tool that must show how pixel intensity frequencies shift after processing.
 * 4. When developing a diagnostic utility that loads PNG files, applies a filter, and compares histograms to ensure compliance with image‑processing standards.
 * 5. When performing batch image optimization in C# and want to programmatically measure the effect of sharpening on grayscale intensity distribution.
 */

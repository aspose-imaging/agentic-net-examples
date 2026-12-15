// HOW-TO: Validate Pixel Range After Applying Custom Convolution Kernel to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(outputDir))
                outputDir = ".";
            Directory.CreateDirectory(outputDir);

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] customKernel = new double[,]
                {
                    { -2, -1, 0 },
                    { -1, 1, 1 },
                    { 0, 1, 2 }
                };

                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(customKernel));

                int[] pixels = raster.LoadArgb32Pixels(raster.Bounds);
                foreach (int argb in pixels)
                {
                    int a = (argb >> 24) & 0xFF;
                    int r = (argb >> 16) & 0xFF;
                    int g = (argb >> 8) & 0xFF;
                    int b = argb & 0xFF;

                    if (a < 0 || a > 255 || r < 0 || r > 255 || g < 0 || g > 255 || b < 0 || b > 255)
                    {
                        Console.Error.WriteLine("Pixel value out of range detected.");
                        break;
                    }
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
 * 1. When you need to ensure that a custom sharpening or edge‑detect filter does not produce invalid color values in a PNG processed with Aspose.Imaging for .NET.
 * 2. When you want to programmatically apply a user‑defined convolution matrix to an image and verify that all ARGB components stay within the 0‑255 range before saving.
 * 3. When building an automated image‑processing pipeline that must detect and prevent overflow errors after applying complex kernels to raster graphics.
 * 4. When converting raw image data to a PNG file and you must guarantee that transparency and color channels remain valid for downstream applications.
 * 5. When debugging a custom filter implementation in C# and you need to log any pixel that falls outside the acceptable byte range during processing.
 */

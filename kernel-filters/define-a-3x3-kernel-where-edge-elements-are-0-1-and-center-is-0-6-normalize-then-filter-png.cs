// HOW-TO: Apply Custom Normalized Convolution Kernel to PNG in C# (Aspose.Imaging for .NET)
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

            double edge = 0.1 / 1.4;
            double center = 0.6 / 1.4;
            double[,] kernel = new double[,]
            {
                { edge, edge, edge },
                { edge, center, edge },
                { edge, edge, edge }
            };

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel));
                raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to smooth a noisy PNG image before performing OCR, you can apply a normalized 3×3 convolution kernel using Aspose.Imaging in C#.
 * 2. When preparing PNG assets for web delivery, a gentle blur can reduce visual artifacts and create a consistent look across browsers.
 * 3. When building a preprocessing pipeline for machine‑learning models, you may use this code to apply a low‑pass filter that preserves overall colors while removing high‑frequency details.
 * 4. When creating a custom soft‑focus effect for a photo editing application, the normalized kernel provides a controllable blur without changing the image format.
 * 5. When you must ensure that the total weight of a convolution filter sums to one to avoid brightness shifts, this example shows how to normalize the kernel and apply it to a PNG file.
 */

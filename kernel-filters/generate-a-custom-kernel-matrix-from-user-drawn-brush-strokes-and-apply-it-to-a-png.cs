// HOW-TO: Apply Custom Brush Stroke Kernel to PNG Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] customKernel = new double[,]
            {
                { 0.25, 0,    0,    0,    0    },
                { 0,    0.2,  0,    0,    0    },
                { 0,    0,    0.1,  0,    0    },
                { 0,    0,    0,    0.2,  0    },
                { 0,    0,    0,    0,    0.25 }
            };

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var filterOptions = new ConvolutionFilterOptions(customKernel);
                raster.Filter(raster.Bounds, filterOptions);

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
 * 1. When you need to simulate a hand‑drawn brush effect on a PNG by applying a custom convolution kernel.
 * 2. When you want to enhance or attenuate specific pixel regions of a raster image using user‑defined weights.
 * 3. When you must process a PNG in a server‑side C# application without external native libraries.
 * 4. When you need to create a repeatable image filter based on artist‑drawn patterns for batch processing.
 * 5. When you are building a graphics editor that lets users define their own filter kernels and apply them to PNG files.
 */

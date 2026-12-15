// HOW-TO: Apply Normalized Custom Convolution Kernel to PNG in C# (Aspose.Imaging for .NET)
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
            string inputPath = "template.png";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel = new double[,]
                {
                    { 0.25, 0,    0,    0,    0    },
                    { 0,    0.2,  0,    0,    0    },
                    { 0,    0,    0.1,  0,    0    },
                    { 0,    0,    0,    0.2,  0    },
                    { 0,    0,    0,    0,    0.25 }
                };

                double sum = 0;
                for (int i = 0; i < kernel.GetLength(0); i++)
                {
                    for (int j = 0; j < kernel.GetLength(1); j++)
                    {
                        sum += kernel[i, j];
                    }
                }

                if (sum != 0)
                {
                    for (int i = 0; i < kernel.GetLength(0); i++)
                    {
                        for (int j = 0; j < kernel.GetLength(1); j++)
                        {
                            kernel[i, j] /= sum;
                        }
                    }
                }

                var filterOptions = new ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);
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
 * 1. When you need to blur, sharpen, or otherwise modify a PNG template using a custom weighted kernel in a C# application.
 * 2. When you want to keep the overall image brightness unchanged by normalizing the convolution kernel so its values sum to one.
 * 3. When you are generating dynamic graphics and must programmatically apply a specific smoothing or edge‑enhancement effect to each frame.
 * 4. When you need to preprocess scanned PNG images before OCR by applying a custom filter that reduces noise without altering exposure.
 * 5. When you are building a server‑side image service that applies a user‑defined convolution mask to uploaded PNG files and returns the processed image.
 */

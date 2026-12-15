// HOW-TO: Apply Custom 4x4 Convolution Filter to PNG Image in C# (Aspose.Imaging for .NET)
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    double[,] kernel = new double[4, 4]
                    {
                        { 0.0625, 0.0625, 0.0625, 0.0625 },
                        { 0.0625, 0.0625, 0.0625, 0.0625 },
                        { 0.0625, 0.0625, 0.0625, 0.0625 },
                        { 0.0625, 0.0625, 0.0625, 0.0625 }
                    };

                    ConvolutionFilterOptions filterOptions = new ConvolutionFilterOptions(kernel);
                    raster.Filter(raster.Bounds, filterOptions);

                    PngOptions saveOptions = new PngOptions
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };
                    raster.Save(outputPath, saveOptions);
                }
                else
                {
                    Console.Error.WriteLine("The loaded image is not a raster image.");
                }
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
 * 1. When you need to smooth or blur a PNG raster image using a custom 4×4 averaging kernel in a .NET application.
 * 2. When you want to ensure a convolution kernel’s coefficients sum to one to preserve overall image brightness during processing.
 * 3. When you are building a photo‑editing tool that applies user‑defined convolution filters to PNG files without external libraries.
 * 4. When you must programmatically load, filter, and save PNG images on a server using Aspose.Imaging for .NET.
 * 5. When you need to replace the default 3×3 filter with a larger 4×4 kernel to achieve a specific visual effect such as gentle diffusion.
 */

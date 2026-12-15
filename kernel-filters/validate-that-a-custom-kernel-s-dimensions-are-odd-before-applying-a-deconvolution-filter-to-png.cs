// HOW-TO: Validate Odd Kernel Size Before Applying Deconvolution Filter to PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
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
                { 1, 2, 1 },
                { 2, 4, 2 },
                { 1, 2, 1 }
            };

            int rows = customKernel.GetLength(0);
            int cols = customKernel.GetLength(1);
            if (rows % 2 == 0 || cols % 2 == 0)
            {
                Console.Error.WriteLine("Kernel dimensions must be odd.");
                return;
            }

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var deconvOptions = new Aspose.Imaging.ImageFilters.FilterOptions.DeconvolutionFilterOptions(customKernel);
                raster.Filter(raster.Bounds, deconvOptions);

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to sharpen a PNG image using a custom convolution kernel and must ensure the kernel dimensions are odd to avoid runtime errors.
 * 2. When processing medical or scientific PNG scans where a deconvolution filter is applied and the kernel size must be validated before execution.
 * 3. When building an automated image‑processing pipeline in C# that applies custom deblurring to PNG files and requires pre‑flight checks on kernel dimensions.
 * 4. When integrating Aspose.Imaging into a .NET application to enhance PNG graphics and you want to prevent invalid even‑sized kernels from crashing the filter operation.
 * 5. When creating a desktop tool that lets users upload PNGs and apply custom edge‑enhancement filters, and you need to verify the kernel is odd‑sized before applying the filter.
 */

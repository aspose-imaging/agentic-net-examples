// HOW-TO: Apply 3x3 5x5 and 7x7 Gaussian Blur to PNG in C# (Aspose.Imaging for .NET)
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
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputDir = "Output";
            string outputPath3 = Path.Combine(outputDir, "gaussian_3x3.png");
            string outputPath5 = Path.Combine(outputDir, "gaussian_5x5.png");
            string outputPath7 = Path.Combine(outputDir, "gaussian_7x7.png");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath3));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath5));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath7));

            // 3x3 Gaussian blur
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel3 = new double[,]
                {
                    {0.0625, 0.125, 0.0625},
                    {0.125, 0.25, 0.125},
                    {0.0625, 0.125, 0.0625}
                };
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel3));
                raster.Save(outputPath3, new PngOptions());
            }

            // 5x5 Gaussian blur
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel5 = new double[,]
                {
                    {1.0/273, 4.0/273, 7.0/273, 4.0/273, 1.0/273},
                    {4.0/273,16.0/273,26.0/273,16.0/273,4.0/273},
                    {7.0/273,26.0/273,41.0/273,26.0/273,7.0/273},
                    {4.0/273,16.0/273,26.0/273,16.0/273,4.0/273},
                    {1.0/273, 4.0/273, 7.0/273, 4.0/273,1.0/273}
                };
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel5));
                raster.Save(outputPath5, new PngOptions());
            }

            // 7x7 Gaussian blur
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel7 = new double[,]
                {
                    {1.0/3475, 6.0/3475,15.0/3475,20.0/3475,15.0/3475, 6.0/3475,1.0/3475},
                    {6.0/3475,30.0/3475,75.0/3475,100.0/3475,75.0/3475,30.0/3475,6.0/3475},
                    {15.0/3475,75.0/3475,187.0/3475,250.0/3475,187.0/3475,75.0/3475,15.0/3475},
                    {20.0/3475,100.0/3475,250.0/3475,335.0/3475,250.0/3475,100.0/3475,20.0/3475},
                    {15.0/3475,75.0/3475,187.0/3475,250.0/3475,187.0/3475,75.0/3475,15.0/3475},
                    {6.0/3475,30.0/3475,75.0/3475,100.0/3475,75.0/3475,30.0/3475,6.0/3475},
                    {1.0/3475, 6.0/3475,15.0/3475,20.0/3475,15.0/3475, 6.0/3475,1.0/3475}
                };
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(kernel7));
                raster.Save(outputPath7, new PngOptions());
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
 * 1. When you need to compare the visual effect of different Gaussian blur strengths on a PNG thumbnail for UI design decisions.
 * 2. When generating multiple blurred versions of a product image to create depth‑of‑field previews in an e‑commerce application.
 * 3. When preprocessing images for a machine‑learning pipeline that requires testing various blur kernels to improve model robustness.
 * 4. When creating progressive image loading placeholders where a light, medium, and heavy blur are saved as separate PNG assets.
 * 5. When performing quality‑control checks on scanned documents by applying 3x3, 5x5, and 7x7 blurs to detect noise reduction levels.
 */

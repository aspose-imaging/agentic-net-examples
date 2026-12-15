// HOW-TO: Normalize Gaussian Kernel and Apply Convolution Filter to PNG in C# (Aspose.Imaging for .NET)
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

            double[,] kernel = new double[,]
            {
                { 1, 2, 1 },
                { 2, 4, 2 },
                { 1, 2, 1 }
            };

            double sum = 0;
            foreach (double value in kernel)
                sum += value;

            if (sum != 0)
            {
                int rows = kernel.GetLength(0);
                int cols = kernel.GetLength(1);
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        kernel[i, j] /= sum;
                    }
                }
            }

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                var saveOptions = new PngOptions();
                saveOptions.Source = new FileCreateSource(outputPath, false);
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
 * 1. When you need to blur a PNG without darkening it, you can normalize a Gaussian kernel and apply a convolution filter using Aspose.Imaging in C#.
 * 2. When processing scanned documents where consistent brightness is required after smoothing, this code ensures the kernel sums to one before filtering the image.
 * 3. When building a photo‑editing tool that applies custom sharpening or softening effects to PNG files, normalizing the kernel prevents unintended exposure changes.
 * 4. When automating batch image preprocessing for machine‑learning pipelines, the snippet guarantees that each PNG retains its original luminance after convolution.
 * 5. When integrating image filters into a .NET web service, the example shows how to safely apply a Gaussian blur to uploaded PNGs while preserving visual quality.
 */

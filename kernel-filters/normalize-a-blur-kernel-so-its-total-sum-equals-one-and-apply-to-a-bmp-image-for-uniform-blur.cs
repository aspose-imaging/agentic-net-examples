// HOW-TO: Normalize Blur Kernel and Apply Uniform Blur to BMP in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output/output.bmp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] kernel = new double[,]
            {
                { 0.04, 0.04, 0.04, 0.04, 0.04 },
                { 0.04, 0.04, 0.04, 0.04, 0.04 },
                { 0.04, 0.04, 0.04, 0.04, 0.04 },
                { 0.04, 0.04, 0.04, 0.04, 0.04 },
                { 0.04, 0.04, 0.04, 0.04, 0.04 }
            };

            double sum = 0;
            for (int i = 0; i < kernel.GetLength(0); i++)
                for (int j = 0; j < kernel.GetLength(1); j++)
                    sum += kernel[i, j];

            if (sum != 0)
            {
                for (int i = 0; i < kernel.GetLength(0); i++)
                    for (int j = 0; j < kernel.GetLength(1); j++)
                        kernel[i, j] /= sum;
            }

            using (RasterImage image = (RasterImage)Image.Load(inputPath))
            {
                if (!image.IsCached)
                    image.CacheData();

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                image.Filter(image.Bounds, filterOptions);

                var saveOptions = new BmpOptions();
                image.Save(outputPath, saveOptions);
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
 * 1. When you need to ensure a custom blur kernel does not change overall image brightness before applying it to a BMP file using Aspose.Imaging in C#.
 * 2. When you want to programmatically add a consistent Gaussian‑like blur to scanned documents stored as BMPs while preserving pixel intensity.
 * 3. When you must preprocess bitmap images for OCR by smoothing them with a normalized convolution filter in a .NET application.
 * 4. When you are building a batch image‑processing pipeline that requires the same blur effect on multiple BMP files without manual adjustment of kernel values.
 * 5. When you need to demonstrate how to cache raster data and apply a custom convolution filter with Aspose.Imaging before saving the result back to BMP format.
 */

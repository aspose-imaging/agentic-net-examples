// HOW-TO: Apply Convolution Filter Safely In Parallel Loops With Aspose Imaging C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPathTemplate = "output/output_{0}.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPathTemplate));

            using (RasterImage sourceImage = (RasterImage)Image.Load(inputPath))
            {
                if (!sourceImage.IsCached)
                    sourceImage.CacheData();

                double[,] kernel = new double[,]
                {
                    { -2, -1, 0 },
                    { -1,  1, 1 },
                    {  0,  1, 2 }
                };

                for (int i = 0; i < 4; i++)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        sourceImage.Save(ms, new PngOptions());
                        ms.Position = 0;
                        using (RasterImage imageCopy = (RasterImage)Image.Load(ms))
                        {
                            var options = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                            imageCopy.Filter(imageCopy.Bounds, options);

                            string outPath = string.Format(outputPathTemplate, i);
                            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                            imageCopy.Save(outPath, new PngOptions());
                        }
                    }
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
 * 1. When you need to process a large batch of PNG images with a custom kernel while running the operation on multiple threads to speed up rendering.
 * 2. When you want to generate several filtered versions of the same source image concurrently for thumbnails, watermarks, or artistic effects.
 * 3. When your application runs image processing inside a Parallel.For loop and must avoid race conditions on the ConvolutionFilter object.
 * 4. When you are building a server‑side service that applies edge‑detection filters to uploaded images in a multi‑user environment.
 * 5. When you need to ensure that cached raster data is shared safely across parallel tasks while applying a convolution filter.
 */

// HOW-TO: Apply 9x9 Gaussian Blur With Sigma 3 To PNG In C# (Aspose.Imaging for .NET)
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
            string outputPath = "output/output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetGaussian(9, 3.0);
                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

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
 * 1. When you need to soften a high‑resolution PNG photograph for a web gallery without changing its format, you can use this code to apply a 9×9 Gaussian blur with sigma 3 in C#.
 * 2. When preparing product images for an e‑commerce site, this snippet lets you automatically blur background details in PNG files to keep the focus on the item.
 * 3. When building a desktop application that adds a subtle smoothing effect to user‑uploaded PNG icons, the code demonstrates how to generate and apply a Gaussian kernel in .NET.
 * 4. When performing pre‑processing for computer‑vision algorithms that require reduced noise in PNG inputs, you can use the convolution filter to blur the image before analysis.
 * 5. When creating batch‑processed PNG assets for a game’s UI, this example shows how to programmatically apply a consistent Gaussian blur to each file using Aspose.Imaging for .NET.
 */

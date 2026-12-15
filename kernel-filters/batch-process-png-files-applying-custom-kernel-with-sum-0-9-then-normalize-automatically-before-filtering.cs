// HOW-TO: Batch Apply Custom Convolution Kernel to PNG Images in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "Input";
            string outputDirectory = "Output";

            if (!Directory.Exists(inputDirectory))
            {
                Directory.CreateDirectory(inputDirectory);
                Console.WriteLine($"Input directory created at: {inputDirectory}. Add files and rerun.");
                return;
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] files = Directory.GetFiles(inputDirectory, "*.png");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    continue;
                }

                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputDirectory, fileName + "_filtered.png");

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
                {
                    double[,] kernel = new double[,]
                    {
                        { 0.0, 0.0, 0.0 },
                        { 0.0, 0.9, 0.0 },
                        { 0.0, 0.0, 0.0 }
                    };

                    var filterOptions = new ConvolutionFilterOptions(kernel);

                    raster.Filter(raster.Bounds, filterOptions);

                    var options = new PngOptions()
                    {
                        Source = new FileCreateSource(outputPath, false)
                    };

                    raster.Save(outputPath, options);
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
 * 1. When you need to uniformly adjust the brightness of a large set of PNG files by applying a custom convolution kernel.
 * 2. When you want to preprocess product photos in a folder before uploading them to an e‑commerce site, ensuring each image is filtered with the same kernel.
 * 3. When you are building a C# batch‑processing tool that automatically normalizes and saves filtered PNGs for a machine‑learning dataset.
 * 4. When you must apply a lightweight sharpening or smoothing effect to all PNG assets in a game development pipeline without manually editing each file.
 * 5. When you need to programmatically apply a custom filter to PNG screenshots captured from an application and store the results in a separate output folder.
 */

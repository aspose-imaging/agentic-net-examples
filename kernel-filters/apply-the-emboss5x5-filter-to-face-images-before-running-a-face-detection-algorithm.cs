// HOW-TO: Apply Emboss 5x5 Filter to JPEG Image in C# With Aspose.Imaging (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.jpg";
        string outputPath = "output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = image as Aspose.Imaging.RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(ConvolutionFilter.Emboss5x5));
                raster.Save(outputPath);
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
 * 1. When you need to enhance facial features in a JPEG before feeding it to a face detection algorithm, you can use this code to apply an emboss filter.
 * 2. When preprocessing portrait photos for a security system that requires edge‑enhanced images, the example shows how to load, filter, and save the image in C#.
 * 3. When integrating Aspose.Imaging into a .NET application to automatically preprocess scanned ID cards, the code demonstrates applying a 5×5 emboss convolution.
 * 4. When building a batch‑processing tool that prepares images for machine‑learning models, you can use this snippet to apply the emboss filter to each file and store the result.
 * 5. When troubleshooting image quality issues in a facial recognition pipeline, the example lets you quickly test the effect of an emboss filter on PNG or JPEG inputs.
 */

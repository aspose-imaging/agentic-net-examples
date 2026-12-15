// HOW-TO: Apply Emboss and Gaussian Blur Filters to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\input.png";
        string outputPath = "output\\output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var embossOptions = new ConvolutionFilterOptions(ConvolutionFilter.Emboss5x5);
                raster.Filter(raster.Bounds, embossOptions);

                var gaussianOptions = new ConvolutionFilterOptions(ConvolutionFilter.GetGaussian(3, 1.0));
                raster.Filter(raster.Bounds, gaussianOptions);

                var saveOptions = new PngOptions();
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
 * 1. When you need to give a PNG photo a raised‑edge effect and then soften it with a subtle blur for a stylized UI thumbnail.
 * 2. When preparing product images for an e‑commerce site where embossing highlights texture before applying a Gaussian blur to reduce noise.
 * 3. When creating artistic filters in a desktop C# application that first emphasizes edges with an emboss filter and then smooths the result with a blur.
 * 4. When processing scanned documents in PNG format to accentuate fine details and then apply a blur to hide scanning artifacts using Aspose.Imaging.
 * 5. When building an automated batch job that applies a 5×5 emboss kernel followed by a 3‑pixel Gaussian blur to a collection of PNG assets.
 */

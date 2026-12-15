// HOW-TO: Sharpen a PNG Drawing with 5x5 Filter in C# (Aspose.Imaging for .NET)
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
            string inputPath = "input.drawing.png";
            string outputPath = "output/output_sharpened.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = image as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                raster.Filter(raster.Bounds,
                    new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(
                        Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.Sharpen5x5));

                raster.Save(outputPath, new PngOptions());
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
 * 1. When you need to enhance the edges of a scanned engineering drawing saved as PNG without altering its original brightness, you can apply the Sharpen5x5 filter using Aspose.Imaging in C#.
 * 2. When preparing product diagrams for a web catalog, you can automatically sharpen the PNG illustrations to improve visual clarity while keeping the same lighting using the provided code.
 * 3. When converting hand‑drawn sketches to digital assets, the code lets you boost detail in the raster image by applying a 5×5 sharpening convolution without changing overall tone.
 * 4. When building a batch‑processing tool that cleans up multiple PNG drawings, you can load each file, apply the Sharpen5x5 filter, and save the result with Aspose.Imaging to maintain consistent brightness.
 * 5. When integrating image enhancement into a C# desktop application for architects, this snippet shows how to sharpen blueprint PNG files while preserving their original brightness levels.
 */

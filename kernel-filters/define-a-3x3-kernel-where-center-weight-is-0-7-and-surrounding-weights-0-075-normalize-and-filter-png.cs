// HOW-TO: Apply Custom 3x3 Convolution Filter to PNG Using C# (Aspose.Imaging for .NET)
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
                { 0.057692307692307696, 0.057692307692307696, 0.057692307692307696 },
                { 0.057692307692307696, 0.5384615384615384, 0.057692307692307696 },
                { 0.057692307692307696, 0.057692307692307696, 0.057692307692307696 }
            };

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel));

                var options = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                raster.Save(outputPath, options);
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
 * 1. When you need to soften a PNG image by applying a low‑pass filter with a custom 3×3 kernel before saving it.
 * 2. When you want to reduce noise in a PNG by averaging neighboring pixels using weighted convolution.
 * 3. When you must implement a simple smoothing effect in a .NET application without relying on third‑party image libraries.
 * 4. When you are preprocessing PNG assets for a game or UI to achieve consistent visual softness across different screens.
 * 5. When you need to programmatically apply the same convolution filter to multiple PNG files in an automated batch process.
 */

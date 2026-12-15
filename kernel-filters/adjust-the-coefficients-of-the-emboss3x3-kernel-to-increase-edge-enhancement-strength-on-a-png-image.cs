// HOW-TO: Increase Edge Enhancement Strength on PNG Using Custom Emboss Kernel in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input/input.png";
        string outputPath = "output/output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                double[,] kernel = new double[,]
                {
                    { -4, -2, 0 },
                    { -2,  2, 2 },
                    {  0,  2, 4 }
                };

                var filterOptions = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                var saveOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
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
 * 1. When you need to sharpen the details of a PNG photograph for a web gallery by applying a stronger emboss filter with Aspose.Imaging in C#.
 * 2. When preparing product images for an e‑commerce site and want to emphasize edges to make items stand out using a custom convolution kernel.
 * 3. When processing scanned documents in a .NET application and require enhanced edge contrast to improve OCR accuracy.
 * 4. When creating stylized graphics for a game UI and need to apply a high‑intensity emboss effect to PNG assets programmatically.
 * 5. When automating batch image enhancement in a server‑side C# service and want to adjust the emboss kernel coefficients to control the level of edge definition.
 */

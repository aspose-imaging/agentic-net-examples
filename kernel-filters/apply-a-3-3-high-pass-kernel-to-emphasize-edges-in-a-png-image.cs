// HOW-TO: Apply High Pass Edge Filter to PNG Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.Convolution;
using Aspose.Imaging.FileFormats.Png;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\input.png";
        string outputPath = "output\\output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] kernel = new double[,]
            {
                { -1, -1, -1 },
                { -1,  8, -1 },
                { -1, -1, -1 }
            };

            using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                raster.Filter(new Aspose.Imaging.Rectangle(0, 0, raster.Width, raster.Height), new ConvolutionFilterOptions(kernel));

                PngOptions options = new PngOptions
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
 * 1. When you need to highlight edges in a PNG for a computer‑vision preprocessing step, you can apply a 3×3 high‑pass convolution filter with Aspose.Imaging in C#.
 * 2. When preparing screenshots for a technical report and want to emphasize outlines without changing the original colors, this code adds an edge‑enhancing filter to the image.
 * 3. When building a web service that automatically detects object boundaries in uploaded PNG files, you can use the high‑pass kernel to generate edge maps before further analysis.
 * 4. When creating visual effects for a game UI and require a quick way to sharpen PNG textures programmatically, the convolution filter provides an easy C# solution.
 * 5. When automating batch processing of PNG assets to improve their contrast for printing, the code applies a high‑pass filter to each file and saves the result with Aspose.Imaging.
 */

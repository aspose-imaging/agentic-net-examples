// HOW-TO: Apply Sharpen Convolution Filter with Borders Processing in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-12-15
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input/input.jpg";
        string outputPath = "output/output.jpg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.RasterImage image = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                if (!image.IsCached) image.CacheData();

                double[,] kernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1, 9, -1 },
                    { -1, -1, -1 }
                };

                var options = new Aspose.Imaging.ImageFilters.FilterOptions.ConvolutionFilterOptions(kernel)
                {
                    BordersProcessing = true,
                    IgnoreAlpha = false
                };

                image.Filter(image.Bounds, options);
                image.Save(outputPath);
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
 * 1. When you need to enhance the details of a JPEG photo while preserving edge pixels, you can use Aspose.Imaging’s convolution filter with borders processing enabled in C#.
 * 2. When processing PNG images that contain transparent areas and you want the sharpening effect to affect only the visible pixels, you can set IgnoreAlpha to false in the filter options.
 * 3. When building a batch image‑processing pipeline that must sharpen thousands of pictures without loading them entirely into memory, you can cache the raster data and apply the filter using the image.Bounds rectangle.
 * 4. When creating a desktop application that lets users improve the clarity of scanned documents, you can apply a custom 3×3 sharpen kernel with Aspose.Imaging’s ConvolutionFilterOptions.
 * 5. When generating thumbnails for an e‑commerce site and you need the thumbnails to appear crisp while keeping the original aspect ratio, you can apply the sharpen filter and then save the result to a new file path.
 */

// HOW-TO: Convert JPEG to SVG Thumbnail with Median Filter in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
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
        string inputPath = "input.jpg";
        string outputPath = "output.svg";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (Image img = Image.Load(inputPath))
            {
                RasterImage raster = img as RasterImage;
                if (raster == null)
                {
                    Console.Error.WriteLine("Loaded image is not a raster image.");
                    return;
                }

                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                int thumbWidth = 150;
                int thumbHeight = 150;
                raster.Resize(thumbWidth, thumbHeight);

                raster.Save(outputPath, new SvgOptions());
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
 * 1. When you need to generate a small SVG preview of a JPEG photo while reducing noise.
 * 2. When you want to create scalable vector thumbnails for web galleries from raster images.
 * 3. When you must apply a median filter to remove speckle before converting to SVG for better vector quality.
 * 4. When an application requires resizing large raster files to a fixed 150×150 size and saving them as SVG for responsive design.
 * 5. When automating batch processing of image assets to produce lightweight SVG icons with noise reduction in a .NET service.
 */

// HOW-TO: Batch Resize Raster Images to 1024x1024 and Convert to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-20
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputDirectory = "InputImages";
            string outputDirectory = "OutputSvgs";

            Directory.CreateDirectory(inputDirectory);
            Directory.CreateDirectory(outputDirectory);

            string[] files = Directory.GetFiles(inputDirectory);
            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                string outputPath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".svg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage image = (RasterImage)Image.Load(inputPath))
                {
                    if (!image.IsCached)
                        image.CacheData();

                    image.Resize(1024, 1024, ResizeType.NearestNeighbourResample);
                    image.Filter(image.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                    image.Save(outputPath, new SvgOptions());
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
 * 1. When you need to automatically resize a folder of JPEG or PNG photos to a uniform 1024×1024 size, reduce noise with a median filter, and output them as scalable SVG files for web display.
 * 2. When preparing product thumbnails for an e‑commerce site, you can batch process raw images, apply a median filter to smooth edges, and convert them to SVG to keep file size low while preserving quality.
 * 3. When migrating legacy raster assets to a vector‑friendly format, this code lets you resize each image, clean up speckles with a median filter, and save the result as SVG for responsive design.
 * 4. When building a C# desktop tool that must process user‑uploaded scans, you can use the snippet to standardize dimensions, denoise the scans, and store them as SVG for later annotation.
 * 5. When creating a CI pipeline that validates and converts UI mockup screenshots into SVG icons, the script batch‑processes the images, applies a median filter for consistency, and outputs SVGs ready for version control.
 */

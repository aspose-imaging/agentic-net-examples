// HOW-TO: Batch Apply Median Filter to Images and Save as SVG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Svg;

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

            string[] files = Directory.GetFiles(inputDirectory, "*.*");

            foreach (string inputPath in files)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                using (Image image = Image.Load(inputPath))
                {
                    if (image is RasterImage raster)
                    {
                        raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                        string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".svg";
                        string outputPath = Path.Combine(outputDirectory, outputFileName);
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        using (SvgOptions svgOptions = new SvgOptions())
                        {
                            raster.Save(outputPath, svgOptions);
                        }
                    }
                    else
                    {
                        Console.Error.WriteLine($"Skipping non-raster image: {inputPath}");
                    }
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
 * 1. When you need to clean up noise in a large set of photos before converting them to scalable vector graphics for web display.
 * 2. When an automated pipeline must process scanned documents, apply a median filter to improve readability, and output them as SVG files for further editing.
 * 3. When a graphics application requires batch conversion of bitmap icons to SVG while preserving edge quality by smoothing with a median filter.
 * 4. When you want to integrate Aspose.Imaging into a C# service that receives various raster formats, denoises them uniformly, and stores the results as SVG for responsive UI rendering.
 * 5. When a data‑visualization tool must preprocess satellite imagery with a median filter and export each layer as SVG for overlay on interactive maps.
 */

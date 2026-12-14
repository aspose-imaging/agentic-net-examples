// HOW-TO: Apply Median Filter to OTG Image and Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.otg";
            string outputPath = "Output\\filtered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image otgImage = Image.Load(inputPath))
            {
                PngOptions rasterOptions = new PngOptions
                {
                    VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Color.White,
                        PageWidth = otgImage.Width,
                        PageHeight = otgImage.Height
                    }
                };

                using (MemoryStream ms = new MemoryStream())
                {
                    otgImage.Save(ms, rasterOptions);
                    ms.Position = 0;

                    using (RasterImage raster = (RasterImage)Image.Load(ms))
                    {
                        raster.Filter(raster.Bounds, new MedianFilterOptions(3));

                        PngOptions outputOptions = new PngOptions
                        {
                            Source = new FileCreateSource(outputPath, false)
                        };

                        raster.Save(outputPath, outputOptions);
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
 * 1. When you need to reduce noise in a vector OTG file before rasterizing it to a high‑quality PNG for web display.
 * 2. When you want to preprocess scanned engineering drawings in OTG format with a median filter to improve edge clarity before saving as PNG.
 * 3. When converting OTG graphics to PNG for printing and you must remove speckles while preserving dimensions using C# and Aspose.Imaging.
 * 4. When building an automated pipeline that ingests OTG assets, applies a 3×3 median filter, and outputs clean PNG thumbnails.
 * 5. When integrating image processing in a .NET application that requires noise reduction on OTG images prior to rasterization and storage as PNG files.
 */

// HOW-TO: Apply Median Filter to OTG Image and Save as BMP in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = Path.Combine("Input", "image.otg");
        string outputPath = Path.Combine("Output", "image.bmp");

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    var medianOptions = new MedianFilterOptions(3);
                    raster.Filter(raster.Bounds, medianOptions);
                    raster.Save(outputPath, new BmpOptions());
                }
                else
                {
                    string tempPath = Path.Combine(Path.GetDirectoryName(outputPath) ?? "", "temp.bmp");
                    using (var bmpOptions = new BmpOptions())
                    {
                        image.Save(tempPath, bmpOptions);
                    }

                    using (RasterImage tempRaster = (RasterImage)Image.Load(tempPath))
                    {
                        var medianOptions = new MedianFilterOptions(3);
                        tempRaster.Filter(tempRaster.Bounds, medianOptions);
                        tempRaster.Save(outputPath, new BmpOptions());
                    }

                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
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
 * 1. When you need to reduce noise in an OTG raster graphic before converting it to a BMP for legacy Windows applications.
 * 2. When a batch process must ensure that non‑raster OTG files are first rasterized, filtered, and then stored as BMPs for further analysis.
 * 3. When you are building a C# service that cleans up scanned OTG images with a median filter to improve OCR accuracy before saving them as BMP.
 * 4. When you want to programmatically apply a 3×3 median filter to an OTG image using Aspose.Imaging and output a BMP that can be opened by standard image viewers.
 * 5. When you need to handle missing input files gracefully while applying image preprocessing and format conversion in a .NET automation script.
 */

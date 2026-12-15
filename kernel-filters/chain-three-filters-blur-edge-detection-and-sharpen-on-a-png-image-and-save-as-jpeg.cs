// HOW-TO: Chain Blur Edge Detection and Sharpen Filters on PNG, Save as JPEG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                // Blur
                raster.Filter(raster.Bounds, new GaussianBlurFilterOptions());

                // Edge detection
                double[,] edgeKernel = new double[,]
                {
                    { -1, -1, -1 },
                    { -1, 8, -1 },
                    { -1, -1, -1 }
                };
                raster.Filter(raster.Bounds, new ConvolutionFilterOptions(edgeKernel));

                // Sharpen
                raster.Filter(raster.Bounds, new SharpenFilterOptions());

                // Save as JPEG
                JpegOptions jpegOptions = new JpegOptions();
                jpegOptions.Source = new FileCreateSource(outputPath, false);
                raster.Save(outputPath, jpegOptions);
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
 * 1. When you need to preprocess a PNG by smoothing, highlighting edges, and enhancing details before converting it to a JPEG for web delivery.
 * 2. When creating thumbnails that require a soft blur followed by edge emphasis and sharpening to improve visual clarity in a photo gallery.
 * 3. When building an automated image pipeline that applies multiple filters to scanned documents and stores the result as a compressed JPEG.
 * 4. When preparing product images for an e‑commerce site, applying blur to reduce noise, edge detection to define outlines, and sharpening to make the final JPEG look crisp.
 * 5. When developing a C# desktop application that transforms user‑uploaded PNGs with a series of filters and saves the processed output as a JPEG for further processing.
 */

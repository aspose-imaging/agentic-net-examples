// HOW-TO: Apply 10‑pixel Motion Blur to BMP and Save as JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;
using Aspose.Imaging.ImageFilters.Convolution;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                var kernel = ConvolutionFilter.GetBlurMotion(10, 0);
                var filterOptions = new ConvolutionFilterOptions(kernel);
                raster.Filter(raster.Bounds, filterOptions);

                var jpegOptions = new JpegOptions();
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
 * 1. When you need to add a realistic motion‑blur effect to a BMP photo before converting it to a smaller JPEG for web publishing.
 * 2. When an automated image‑processing pipeline must transform legacy BMP assets into compressed JPEGs while applying a 10‑pixel directional blur.
 * 3. When a desktop application creates thumbnails with motion blur from high‑resolution BMP scans to simulate camera movement.
 * 4. When you are preparing product screenshots in BMP format for an e‑commerce site and want to soften edges with motion blur before saving as JPEG.
 * 5. When a batch job processes scanned documents, applying a motion‑blur filter to reduce noise and then saving them as JPEGs for archival storage.
 */

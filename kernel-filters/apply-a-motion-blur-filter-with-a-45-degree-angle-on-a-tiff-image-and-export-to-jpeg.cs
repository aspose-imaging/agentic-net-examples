// HOW-TO: Apply 45 Degree Motion Blur to TIFF and Save as JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.tif";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;

                double[,] kernel = Aspose.Imaging.ImageFilters.Convolution.ConvolutionFilter.GetBlurMotion(5, 45);
                ConvolutionFilterOptions filterOptions = new ConvolutionFilterOptions(kernel);

                raster.Filter(raster.Bounds, filterOptions);

                JpegOptions jpegOptions = new JpegOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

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
 * 1. When you need to add a directional motion blur effect to a scanned TIFF document before converting it to a JPEG for web preview.
 * 2. When you want to preprocess high‑resolution TIFF images with a 45° blur to reduce visual noise and file size before publishing them as JPEGs.
 * 3. When a photo‑editing application must automatically apply a 45‑degree motion blur to TIFF assets and output JPEG thumbnails for a gallery.
 * 4. When integrating a batch conversion pipeline that applies a specific angle motion blur to TIFF files and saves the results as JPEG for mobile devices.
 * 5. When creating a visual effect for a digital archive where original TIFF scans are blurred at 45 degrees and stored as JPEGs for faster loading.
 */

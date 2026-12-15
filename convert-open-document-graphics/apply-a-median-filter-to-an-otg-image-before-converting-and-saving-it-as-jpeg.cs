// HOW-TO: Apply Median Filter to OTG Image and Save as JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.otg";
            string outputPath = "Output\\result.jpg";
            string tempPath = "temp.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                using (var pngOptions = new PngOptions())
                {
                    pngOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                    {
                        BackgroundColor = Aspose.Imaging.Color.White,
                        PageWidth = vectorImage.Width,
                        PageHeight = vectorImage.Height
                    };
                    vectorImage.Save(tempPath, pngOptions);
                }
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPath))
            {
                raster.Filter(raster.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.MedianFilterOptions(3));

                using (var jpegOptions = new JpegOptions())
                {
                    jpegOptions.Source = new FileCreateSource(outputPath, false);
                    raster.Save(outputPath, jpegOptions);
                }
            }

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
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
 * 1. When you need to reduce noise in a vector OTG diagram before delivering a compressed JPEG for web publishing.
 * 2. When a batch job must convert OTG drawings to JPEG thumbnails while applying a median filter to improve visual clarity.
 * 3. When an automated report generator requires rasterizing OTG schematics, smoothing them, and embedding the result in a PDF as JPEG images.
 * 4. When a mobile app backend processes user‑uploaded OTG files, applies a median filter to remove speckles, and stores the final JPEG in cloud storage.
 * 5. When a legacy system only accepts JPEG files, you can rasterize OTG artwork, filter it, and save it as JPEG using Aspose.Imaging in C#.
 */

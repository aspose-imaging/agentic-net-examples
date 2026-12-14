// HOW-TO: Apply Gaussian Blur to ODG and Convert to JPEG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.odg");
            string outputPath = Path.Combine("Output", "sample.jpg");
            string tempPngPath = Path.Combine("Output", "temp.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(tempPngPath));

            using (Image vectorImage = Image.Load(inputPath))
            {
                PngOptions pngOptions = new PngOptions();
                pngOptions.VectorRasterizationOptions = new VectorRasterizationOptions
                {
                    BackgroundColor = Color.White,
                    PageWidth = vectorImage.Width,
                    PageHeight = vectorImage.Height
                };
                vectorImage.Save(tempPngPath, pngOptions);
            }

            using (RasterImage raster = (RasterImage)Image.Load(tempPngPath))
            {
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions();
                blurOptions.Radius = 5;
                blurOptions.Sigma = 2.0;
                raster.Filter(raster.Bounds, blurOptions);

                JpegOptions jpegOptions = new JpegOptions();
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
 * 1. When you need to soften the edges of an OpenDocument graphics (ODG) illustration before delivering it as a JPEG for web publishing.
 * 2. When a batch process must rasterize vector ODG files, apply a blur effect, and store the results as compressed JPEGs for email attachments.
 * 3. When generating preview thumbnails of ODG drawings with a subtle blur to hide sensitive details while keeping the file size low.
 * 4. When integrating Aspose.Imaging into a C# application that requires converting blurred ODG artwork into JPEG for use in reports or PDFs.
 * 5. When automating the preparation of ODG‑based marketing assets by applying a Gaussian blur and saving them as JPEGs for social‑media platforms.
 */

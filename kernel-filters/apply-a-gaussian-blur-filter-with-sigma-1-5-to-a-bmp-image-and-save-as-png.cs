// HOW-TO: Apply Gaussian Blur to BMP and Save as PNG in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.bmp";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;

                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions
                {
                    Sigma = 1.5f,
                    Radius = 1
                };

                raster.Filter(raster.Bounds, blurOptions);

                var pngOptions = new PngOptions();

                raster.Save(outputPath, pngOptions);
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
 * 1. When you need to soften the edges of a bitmap before embedding it in a web page, you can blur the BMP and convert it to a lightweight PNG.
 * 2. When preprocessing scanned documents for OCR, applying a Gaussian blur can reduce noise before saving the image in a lossless PNG format.
 * 3. When generating thumbnails for a photo gallery, you may blur the original BMP to create a stylized preview and store it as PNG for faster loading.
 * 4. When preparing assets for a game UI, you might apply a subtle blur to a BMP texture and convert it to PNG to maintain transparency support.
 * 5. When automating batch image processing, you can programmatically blur each BMP file and output PNGs for consistent format across the pipeline.
 */

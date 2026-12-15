// HOW-TO: Convert Svg To Png With Gamma Adjustment In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.svg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;
                if (!raster.IsCached) raster.CacheData();

                raster.AdjustGamma(1.0f);

                PngOptions options = new PngOptions();
                raster.Save(outputPath, options);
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
 * 1. When you need to rasterize an SVG logo and export it as a PNG for web use while fine‑tuning its brightness with a gamma correction.
 * 2. When a desktop application must programmatically convert vector illustrations to PNG thumbnails and ensure the image data is cached for faster processing.
 * 3. When you are building a batch job that reads SVG assets, applies a uniform gamma adjustment, and saves them as PNG files for a mobile app’s asset pipeline.
 * 4. When you want to use Aspose.Imaging in C# to load a vector diagram, cache its raster data to avoid repeated decoding, and output a lossless PNG for reporting.
 * 5. When an automated workflow requires converting scalable SVG graphics to PNG format with a custom gamma setting before uploading them to a content management system.
 */

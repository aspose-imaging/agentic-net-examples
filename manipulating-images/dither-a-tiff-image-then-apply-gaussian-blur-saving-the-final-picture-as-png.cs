// HOW-TO: Dither TIFF and Apply Gaussian Blur Then Save as PNG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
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
        string inputPath = "input.tif";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Dither(DitheringMethod.FloydSteinbergDithering, 8);

                var blurOptions = new GaussianBlurFilterOptions(5, 1.0);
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
 * 1. When converting high‑resolution scanned TIFF documents to web‑friendly PNGs while reducing banding with Floyd‑Steinberg dithering.
 * 2. When preparing legacy TIFF graphics for mobile apps by applying a Gaussian blur to soften edges before exporting to PNG.
 * 3. When creating stylized thumbnails from TIFF artwork, using dithering to preserve detail and blur to achieve a smooth background.
 * 4. When processing medical imaging TIFF files to mask noise with a blur filter and outputting lossless PNGs for reporting.
 * 5. When automating a batch pipeline that needs to dither color‑limited TIFFs, blur them for a vintage effect, and store the results as PNG files.
 */

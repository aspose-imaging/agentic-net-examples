// HOW-TO: Adjust TIFF Contrast and Apply Floyd Steinberg Dithering to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.tif";
            string outputPath = "Output\\result.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)image;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.AdjustContrast(0.5f);
                raster.Dither(DitheringMethod.FloydSteinbergDithering, 1);

                PngOptions pngOptions = new PngOptions();
                image.Save(outputPath, pngOptions);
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
 * 1. When you need to improve the visual clarity of a scanned TIFF document and convert it to a smaller PNG for web display, you can adjust its contrast and apply Floyd‑Steinberg dithering with Aspose.Imaging in C#.
 * 2. When preparing legacy medical imaging files in TIFF format for inclusion in a mobile app, you may want to boost contrast and reduce color depth using dithering before saving them as PNGs.
 * 3. When automating a batch workflow that converts high‑resolution TIFF graphics to PNG thumbnails with enhanced contrast and ordered dithering to preserve detail, this code provides a simple solution.
 * 4. When integrating image preprocessing into a document‑management system that requires TIFF files to be normalized and compressed as PNGs with consistent visual quality, adjusting contrast and applying Floyd‑Steinberg dithering is essential.
 * 5. When creating printable assets from TIFF source images where you need to increase contrast and simulate a limited‑color palette before exporting to PNG for downstream design tools, this approach works well.
 */

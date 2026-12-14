// HOW-TO: Crop a Region from OTG Image and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.otg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                if (image is RasterImage raster)
                {
                    if (!raster.IsCached) raster.CacheData();
                    Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(50, 50, 200, 200);
                    raster.Crop(cropRect);
                    raster.Save(outputPath, new PngOptions());
                }
                else
                {
                    string tempPath = Path.Combine(Path.GetDirectoryName(outputPath), "temp.png");
                    image.Save(tempPath, new PngOptions());

                    using (RasterImage tempRaster = (RasterImage)Image.Load(tempPath))
                    {
                        if (!tempRaster.IsCached) tempRaster.CacheData();
                        Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(50, 50, 200, 200);
                        tempRaster.Crop(cropRect);
                        tempRaster.Save(outputPath, new PngOptions());
                    }

                    if (File.Exists(tempPath)) File.Delete(tempPath);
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
 * 1. When you need to extract a specific part of an OTG design and deliver it as a PNG thumbnail for a web preview.
 * 2. When a CAD workflow requires converting vector OTG drawings to raster PNGs after trimming unnecessary margins.
 * 3. When generating cropped PNG assets from OTG files for inclusion in mobile app UI components.
 * 4. When automating batch processing of OTG files to produce fixed‑size PNG snapshots for documentation.
 * 5. When handling mixed OTG content (raster or vector) and ensuring a consistent PNG output after cropping a region.
 */

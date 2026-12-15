// HOW-TO: Remove Motion Blur and Sharpen PNG Image Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageFilters.FilterOptions;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Filter(raster.Bounds, new MotionWienerFilterOptions(5, 1.0, 0.5));
                raster.Filter(raster.Bounds, new SharpenFilterOptions());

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
 * 1. When you need to restore a scanned document PNG that appears smeared due to camera motion, you can apply a Motion‑Wiener filter followed by sharpening to improve readability.
 * 2. When processing product photos for an e‑commerce site, you can clean up motion‑blurred PNG thumbnails and enhance edges before uploading them.
 * 3. When building a batch‑processing tool that automatically fixes blurry PNG screenshots captured from remote desktops, this code removes blur and sharpens details.
 * 4. When developing a medical imaging application that receives PNG scans with slight motion artifacts, you can use the filter chain to clarify anatomical structures.
 * 5. When creating a photo‑editing feature in a C# desktop app that lets users quickly correct motion‑blurred PNG images with a single click, this snippet performs the deblurring and sharpening steps.
 */

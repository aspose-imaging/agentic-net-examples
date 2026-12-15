// HOW-TO: Crop a BMP Image by Pixel Coordinates and Save in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.bmp";
        string outputPath = "output\\cropped.bmp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                using (Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image)
                {
                    if (!raster.IsCached)
                        raster.CacheData();

                    // Define the crop rectangle (x, y, width, height)
                    Aspose.Imaging.Rectangle cropRect = new Aspose.Imaging.Rectangle(50, 30, 200, 150);
                    raster.Crop(cropRect);

                    raster.Save(outputPath, new BmpOptions());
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
 * 1. When you need to extract a specific area from a large BMP screenshot for a UI thumbnail in a C# desktop application.
 * 2. When generating printable cut‑out sections from scanned BMP documents before sending them to a laser cutter.
 * 3. When creating custom sprite sheets by cropping individual frames from a BMP sprite atlas in a game built with .NET.
 * 4. When preprocessing BMP medical images to isolate a region of interest for further analysis in a diagnostic tool.
 * 5. When automating batch processing to remove unwanted borders from BMP files before archiving them in a file‑management system.
 */

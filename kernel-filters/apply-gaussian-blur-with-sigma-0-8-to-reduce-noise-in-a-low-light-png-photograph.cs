// HOW-TO: Apply Gaussian Blur with Sigma 0.8 to PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input\\photo.png";
        string outputPath = "output\\blurred.png";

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
                var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions();
                blurOptions.Sigma = 0.8;
                raster.Filter(raster.Bounds, blurOptions);

                var saveOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                raster.Save(outputPath, saveOptions);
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
 * 1. When you need to reduce noise in a low‑light PNG photograph before further analysis, you can apply a Gaussian blur with sigma 0.8 using Aspose.Imaging in C#.
 * 2. When preparing product images for a web catalog, you may want to smooth minor grain while preserving edges by applying a low‑strength Gaussian blur to PNG files programmatically.
 * 3. When automating a batch of security camera snapshots taken at night, you can use this code to denoise each PNG image with a subtle Gaussian blur before archiving.
 * 4. When integrating image preprocessing into a machine‑learning pipeline, you can quickly clean up noisy PNG inputs by applying a 0.8 sigma Gaussian blur in C#.
 * 5. When creating a mobile app that enhances user‑taken photos in low‑light conditions, you can use Aspose.Imaging to blur PNG images slightly to improve visual quality without heavy processing.
 */

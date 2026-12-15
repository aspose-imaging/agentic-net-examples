// HOW-TO: Apply Floyd Steinberg Dithering to TIFF and Save as PNG in C# (Aspose.Imaging for .NET)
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

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.tif";
            string outputPath = "Output\\dithered.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                raster.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                using (PngOptions pngOptions = new PngOptions())
                {
                    pngOptions.Source = new FileCreateSource(outputPath, false);
                    raster.Save(outputPath, pngOptions);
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
 * 1. When you need to convert high‑color TIFF scans into a smaller 8‑bit PNG for web preview while preserving visual detail with Floyd‑Steinberg dithering.
 * 2. When generating printable line‑art thumbnails from TIFF source images and want a dithered PNG that reduces banding on low‑resolution displays.
 * 3. When preparing legacy TIFF graphics for mobile apps and need to shrink file size by converting to an 8‑bit PNG with error‑diffusion dithering.
 * 4. When creating assets for e‑ink devices where a dithered PNG from a TIFF provides better grayscale representation.
 * 5. When automating a batch process that reads TIFF files, applies Floyd‑Steinberg dithering, and outputs PNGs for archival or distribution.
 */

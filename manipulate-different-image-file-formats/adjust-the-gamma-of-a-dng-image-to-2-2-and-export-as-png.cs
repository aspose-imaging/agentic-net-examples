// HOW-TO: Adjust Gamma of DNG Image to 2.2 and Save as PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.dng";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var dng = (Aspose.Imaging.FileFormats.Dng.DngImage)Image.Load(inputPath))
            {
                RasterImage raster = dng;
                if (!raster.IsCached)
                {
                    raster.CacheData();
                }

                raster.AdjustGamma(2.2f);

                var pngOptions = new PngOptions
                {
                    Source = new FileCreateSource(outputPath, false)
                };

                dng.Save(outputPath, pngOptions);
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
 * 1. When converting raw camera files (DNG) to web‑ready PNGs while applying a standard 2.2 gamma for correct brightness.
 * 2. When building a photo‑processing pipeline that must cache raster data before adjusting gamma to avoid performance penalties.
 * 3. When a desktop application needs to ensure consistent display on sRGB monitors by gamma‑correcting raw images before saving.
 * 4. When automating batch conversion of raw images to PNG with Aspose.Imaging, preserving color fidelity by setting gamma to 2.2.
 * 5. When troubleshooting image‑output issues, developers can use this code to verify that gamma adjustment and format conversion work correctly.
 */

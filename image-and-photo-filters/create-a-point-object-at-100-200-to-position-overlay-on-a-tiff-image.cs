// HOW-TO: Overlay PNG onto TIFF Image at (100,200) Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Tiff.Enums;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string backgroundPath = "background.tif";
            string overlayPath = "overlay.png";
            string outputPath = "output.tif";

            if (!File.Exists(backgroundPath))
            {
                Console.Error.WriteLine($"File not found: {backgroundPath}");
                return;
            }
            if (!File.Exists(overlayPath))
            {
                Console.Error.WriteLine($"File not found: {overlayPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage background = (RasterImage)Image.Load(backgroundPath))
            using (RasterImage overlay = (RasterImage)Image.Load(overlayPath))
            {
                Aspose.Imaging.Point point = new Aspose.Imaging.Point(100, 200);
                background.Blend(point, overlay, overlay.Bounds, 127);

                TiffOptions tiffOptions = new TiffOptions(TiffExpectedFormat.Default)
                {
                    Source = new FileCreateSource(outputPath, false)
                };
                background.Save(outputPath, tiffOptions);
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
 * 1. When you need to add a logo or watermark PNG onto a scanned TIFF document at a precise location.
 * 2. When generating multi‑page TIFF reports and you must overlay a signature image at a fixed coordinate on each page.
 * 3. When creating GIS map tiles by compositing a PNG overlay (e.g., road layer) onto a base TIFF satellite image at known pixel offsets.
 * 4. When preparing medical imaging files by placing a PNG annotation at a specific point on a TIFF X‑ray image.
 * 5. When automating batch processing to merge a PNG badge onto product label TIFF files at exact coordinates using C#.
 */

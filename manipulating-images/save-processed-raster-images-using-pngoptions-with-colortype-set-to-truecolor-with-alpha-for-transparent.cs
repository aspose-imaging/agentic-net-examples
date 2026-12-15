// HOW-TO: Save PNG With Truecolor And Alpha Transparency Using Aspose.Imaging In C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "Input\\sample.png";
                string outputPath = "Output\\sample_processed.png";

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (RasterImage raster = (RasterImage)Image.Load(inputPath))
                {
                    using (PngOptions options = new PngOptions())
                    {
                        options.ColorType = PngColorType.TruecolorWithAlpha;
                        raster.Save(outputPath, options);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to preserve semi‑transparent layers while converting or editing a PNG in a C# application.
 * 2. When exporting processed graphics from a web service that requires 32‑bit PNG files with full alpha channel support.
 * 3. When generating thumbnails for UI elements that must retain original transparency and true‑color fidelity.
 * 4. When batch‑processing scanned images and you want to save them as lossless PNGs without losing any color depth or alpha information.
 * 5. When integrating with a reporting tool that expects PNG images with TruecolorWithAlpha to correctly render overlays and watermarks.
 */

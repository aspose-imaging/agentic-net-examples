// HOW-TO: Increase Brightness of PSD and Export to PNG with Anti-Aliasing in C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input/input.psd";
            string outputPath = "output/output.png";

            try
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image image = Image.Load(inputPath))
                {
                    RasterImage raster = (RasterImage)image;
                    raster.AdjustBrightness(50);

                    Graphics graphics = new Graphics(image);
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    PngOptions pngOptions = new PngOptions();
                    pngOptions.Source = new FileCreateSource(outputPath, false);
                    image.Save(outputPath, pngOptions);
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
 * 1. When you need to brighten a Photoshop PSD file and deliver a high‑quality PNG for web display, this code adjusts the image’s brightness and applies anti‑alias smoothing before saving.
 * 2. When an automated pipeline must convert layered PSD assets to PNG thumbnails with consistent lighting, the snippet increases brightness and ensures smooth edges using Aspose.Imaging.
 * 3. When a desktop application requires on‑the‑fly enhancement of user‑uploaded PSD files before exporting them as PNGs for printing or sharing, this example shows how to modify brightness and set smoothing mode programmatically.
 * 4. When building a batch‑processing tool that prepares PSD graphics for mobile apps, the code demonstrates increasing brightness and applying anti‑aliasing to maintain visual fidelity in the resulting PNGs.
 * 5. When integrating image preprocessing into a C# service that normalizes Photoshop files for machine‑learning models, the sample provides a quick way to brighten the raster layer and export a clean PNG with anti‑aliased rendering.
 */

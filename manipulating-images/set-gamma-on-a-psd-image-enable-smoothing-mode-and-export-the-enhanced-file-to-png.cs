// HOW-TO: Adjust Gamma of PSD and Save as PNG with Anti-Aliasing in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = Path.Combine("Input", "image.psd");
            string outputPath = Path.Combine("Output", "image.png");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image psdImage = Image.Load(inputPath))
            {
                RasterImage raster = (RasterImage)psdImage;
                raster.AdjustGamma(1.2f);

                PngOptions pngOptions = new PngOptions();
                pngOptions.Source = new FileCreateSource(outputPath, false);

                using (RasterImage canvas = (RasterImage)Image.Create(pngOptions, raster.Width, raster.Height))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.DrawImage(raster, 0, 0);
                    canvas.Save();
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
 * 1. When you need to brighten a Photoshop PSD file by adjusting its gamma before delivering a high‑quality PNG for web display.
 * 2. When you want to convert layered PSD artwork to a flat PNG while preserving smooth edges using anti‑aliasing.
 * 3. When an automated image‑processing pipeline must standardize PSD files’ gamma and output them as PNGs for a content management system.
 * 4. When you are building a C# desktop app that renders PSD graphics with smoother rendering and saves them as PNG thumbnails.
 * 5. When you need to batch‑process PSD assets, apply a consistent gamma correction, and generate PNGs with Aspose.Imaging for printing proofs.
 */

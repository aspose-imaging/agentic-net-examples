// HOW-TO: Convert ODG to PNG and Apply Gamma Correction in C# (Aspose.Imaging for .NET)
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

namespace ImagingNet
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = Path.Combine("Input", "sample.odg");
                string outputPath = Path.Combine("Output", "sample.png");

                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (Image odgImage = Image.Load(inputPath))
                {
                    using (PngOptions pngOptions = new PngOptions())
                    {
                        odgImage.Save(outputPath, pngOptions);
                    }
                }

                using (RasterImage raster = (RasterImage)Image.Load(outputPath))
                {
                    if (!raster.IsCached)
                    {
                        raster.CacheData();
                    }

                    raster.AdjustGamma(2.2f);
                    raster.Save(outputPath);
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
 * 1. When you need to display OpenDocument graphics on the web, converting the .odg file to a .png image ensures browser compatibility.
 * 2. When the original ODG artwork appears too dark after conversion, applying a 2.2 gamma correction restores accurate brightness for viewers.
 * 3. When generating thumbnails for a document management system, converting ODG to PNG and adjusting gamma creates consistent, correctly lit preview images.
 * 4. When preparing print‑ready assets from ODG files, the code lets you export to PNG and fine‑tune luminance to match the target output profile.
 * 5. When automating batch processing of ODG drawings, this routine converts each file to PNG and normalizes gamma so the resulting images look the same on different devices.
 */

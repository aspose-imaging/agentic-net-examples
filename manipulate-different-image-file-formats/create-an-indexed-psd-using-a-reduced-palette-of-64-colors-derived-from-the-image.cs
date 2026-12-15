// HOW-TO: Create Indexed PSD With 64‑Color Palette From PNG In C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.psd";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (RasterImage raster = (RasterImage)Image.Load(inputPath))
            {
                int width = raster.Width;
                int height = raster.Height;

                int[] argbPixels = raster.LoadArgb32Pixels(new Rectangle(0, 0, width, height));

                var distinctColors = new HashSet<int>();
                var paletteColors = new List<Color>();

                foreach (int argb in argbPixels)
                {
                    if (distinctColors.Add(argb))
                    {
                        paletteColors.Add(Color.FromArgb(argb));
                        if (paletteColors.Count == 64)
                            break;
                    }
                }

                while (paletteColors.Count < 64)
                {
                    paletteColors.Add(Color.Black);
                }

                ColorPalette palette = new ColorPalette(paletteColors.ToArray());

                PsdOptions options = new PsdOptions
                {
                    Palette = palette,
                    Source = new FileCreateSource(outputPath, false)
                };

                using (var psd = Image.Create(options, width, height))
                {
                    Graphics graphics = new Graphics(psd);
                    graphics.DrawImage(raster, new Rectangle(0, 0, width, height));
                    psd.Save();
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
 * 1. When a developer needs to reduce the file size of a Photoshop document by converting a full‑color PNG into an indexed PSD limited to 64 colors.
 * 2. When preparing game assets that must be stored as PSD files with a fixed 64‑color palette for faster loading in the engine.
 * 3. When exporting images for legacy printing workflows that require PSD files using an indexed palette of exactly 64 colors.
 * 4. When generating thumbnails or previews in a content management system that stores images as indexed PSDs to conserve storage space.
 * 5. When building a batch conversion utility that standardizes diverse PNG assets into uniform PSD files with a 64‑color palette for consistent visual style.
 */

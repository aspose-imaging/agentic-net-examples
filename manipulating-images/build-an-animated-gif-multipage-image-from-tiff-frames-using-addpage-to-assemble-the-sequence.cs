// HOW-TO: Create Animated GIF from Multiple TIFF Frames Using AddPage in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Tiff;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string tiffPath1 = "frame1.tif";
            string tiffPath2 = "frame2.tif";
            string tiffPath3 = "frame3.tif";
            string outputPath = "output/animated.gif";

            if (!File.Exists(tiffPath1))
            {
                Console.Error.WriteLine($"File not found: {tiffPath1}");
                return;
            }
            if (!File.Exists(tiffPath2))
            {
                Console.Error.WriteLine($"File not found: {tiffPath2}");
                return;
            }
            if (!File.Exists(tiffPath3))
            {
                Console.Error.WriteLine($"File not found: {tiffPath3}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<string> tiffPaths = new List<string> { tiffPath1, tiffPath2, tiffPath3 };

            // Load first TIFF to obtain dimensions
            int width, height;
            using (RasterImage firstRaster = (RasterImage)Image.Load(tiffPaths[0]))
            {
                width = firstRaster.Width;
                height = firstRaster.Height;
            }

            GifOptions gifOptions = new GifOptions();

            using (GifImage gif = (GifImage)Image.Create(gifOptions, width, height))
            {
                foreach (string tiffPath in tiffPaths)
                {
                    using (RasterImage raster = (RasterImage)Image.Load(tiffPath))
                    {
                        if (raster.Width != width || raster.Height != height)
                        {
                            raster.Resize(width, height, ResizeType.NearestNeighbourResample);
                        }
                        gif.AddPage(raster);
                    }
                }

                gif.Save(outputPath, gifOptions);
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
 * 1. When you need to convert a series of scanned TIFF pages into a single animated GIF for web preview.
 * 2. When you want to generate a lightweight looping animation from high‑resolution TIFF frames for an email newsletter.
 * 3. When you have medical imaging TIFF slices and need to create an animated GIF to visualize changes over time.
 * 4. When you must combine TIFF screenshots taken at different stages of a UI test into an animated GIF for bug reporting.
 * 5. When you are building a desktop tool that assembles user‑provided TIFF images into an animated GIF slideshow with consistent dimensions.
 */

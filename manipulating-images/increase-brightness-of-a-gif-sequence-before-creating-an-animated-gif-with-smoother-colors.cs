// HOW-TO: Increase Brightness Of GIF Frames Before Saving Animated GIF In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.gif";
        string outputPath = "output.gif";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        string outputDir = Path.GetDirectoryName(outputPath);
        if (string.IsNullOrEmpty(outputDir))
            outputDir = ".";
        Directory.CreateDirectory(outputDir);

        try
        {
            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    using (RasterImage frameRaster = (RasterImage)gif.ActiveFrame)
                    {
                        if (!frameRaster.IsCached)
                            frameRaster.CacheData();

                        frameRaster.AdjustBrightness(50);
                    }
                }

                GifOptions gifOptions = new GifOptions();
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
 * 1. When you need to make a dark animated GIF appear lighter for better visibility on web pages.
 * 2. When processing a series of GIF frames to enhance contrast before re‑encoding them into a smoother animated GIF.
 * 3. When creating a GIF slideshow where each frame must have consistent brightness across different devices.
 * 4. When adjusting legacy GIF assets that were captured in low‑light conditions without losing animation timing.
 * 5. When building an automated image pipeline that brightens each frame of an input GIF before publishing it to a mobile app.
 */

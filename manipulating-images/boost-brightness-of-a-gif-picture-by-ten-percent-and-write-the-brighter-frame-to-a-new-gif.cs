// HOW-TO: Increase GIF Brightness By 10 Percent And Save New GIF In C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.gif";
            string outputPath = "output.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    RasterImage raster = (RasterImage)gif.ActiveFrame;
                    raster.AdjustBrightness(25); // approx 10% of max 255
                }

                GifOptions options = new GifOptions();
                gif.Save(outputPath, options);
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
 * 1. When you need to make an animated GIF appear lighter for a web banner without altering its animation frames, you can adjust its brightness in C# using Aspose.Imaging.
 * 2. When preparing a series of GIFs for a mobile app that requires consistent visual exposure, you can programmatically increase each frame’s brightness by a set percentage.
 * 3. When a client requests a brighter version of an existing GIF for accessibility compliance, you can automate the conversion with Aspose.Imaging’s AdjustBrightness method.
 * 4. When batch‑processing user‑uploaded GIFs to improve visibility on dark backgrounds, you can loop through each frame, boost brightness, and save the result as a new GIF.
 * 5. When integrating image enhancement into a C# workflow that generates promotional GIFs, you can use Aspose.Imaging to adjust brightness and output the modified file without losing animation.
 */

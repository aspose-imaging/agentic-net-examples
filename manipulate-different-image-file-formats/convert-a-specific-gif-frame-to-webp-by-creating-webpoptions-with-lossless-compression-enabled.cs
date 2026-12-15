// HOW-TO: Convert First GIF Frame to Lossless WebP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputGifPath = "input.gif";
            string outputWebpPath = "output\\output.webp";

            if (!File.Exists(inputGifPath))
            {
                Console.Error.WriteLine($"File not found: {inputGifPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputWebpPath));

            using (GifImage gif = (GifImage)Image.Load(inputGifPath))
            {
                if (gif.PageCount == 0)
                {
                    Console.Error.WriteLine("GIF has no frames.");
                    return;
                }

                gif.ActiveFrame = (GifFrameBlock)gif.Pages[0];
                using (RasterImage frameRaster = (RasterImage)gif.ActiveFrame)
                {
                    WebPOptions webpOptions = new WebPOptions
                    {
                        Lossless = true
                    };

                    frameRaster.Save(outputWebpPath, webpOptions);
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
 * 1. When you need to extract a single frame from an animated GIF and store it as a high‑quality, lossless WebP image for web delivery.
 * 2. When you want to reduce the file size of a GIF thumbnail while preserving pixel‑perfect quality by converting it to lossless WebP in a .NET application.
 * 3. When an e‑commerce site requires product animation frames to be saved as WebP for faster loading on browsers that support the format.
 * 4. When a mobile app processes user‑uploaded GIFs and must generate a lossless WebP preview for caching or sharing.
 * 5. When you are building an automated image‑processing pipeline that converts the first frame of each GIF into a lossless WebP asset using Aspose.Imaging for .NET.
 */

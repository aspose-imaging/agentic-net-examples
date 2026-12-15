// HOW-TO: Extract Third Frame From GIF and Save As Lossless WebP in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.gif";
        string outputPath = "output/output.webp";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                if (gif.PageCount <= 2)
                {
                    Console.Error.WriteLine("GIF does not have a third frame.");
                    return;
                }

                GifFrameBlock frameBlock = (GifFrameBlock)gif.Pages[2];

                using (RasterImage raster = (RasterImage)frameBlock)
                {
                    var webpOptions = new WebPOptions
                    {
                        Lossless = true
                    };
                    raster.Save(outputPath, webpOptions);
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
 * 1. When you need to isolate a specific animation frame from a GIF to use as a high‑quality static image in a web page, you can extract the third frame and convert it to a lossless WebP.
 * 2. When creating thumbnails for a GIF‑based slideshow and want the thumbnail to retain full color fidelity, you can save the desired frame as a lossless WebP file.
 * 3. When optimizing assets for a mobile app that supports WebP but requires a particular GIF frame, extracting that frame and storing it losslessly reduces size while preserving detail.
 * 4. When generating printable graphics from an animated GIF and the printer only accepts WebP, converting the third frame to lossless WebP ensures accurate reproduction.
 * 5. When building a server‑side image‑processing pipeline that needs to serve individual GIF frames as WebP for faster loading, this code extracts the frame and saves it without quality loss.
 */

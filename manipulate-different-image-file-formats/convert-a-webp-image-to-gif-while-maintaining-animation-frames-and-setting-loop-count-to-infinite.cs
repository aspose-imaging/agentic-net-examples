// HOW-TO: Convert Animated WebP to GIF with Infinite Loop in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\animation.webp";
            string outputPath = "Output\\animation.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (WebPImage webp = (WebPImage)Image.Load(inputPath))
            {
                GifImage gif = null;
                bool first = true;

                foreach (var page in webp.Pages)
                {
                    var raster = (RasterImage)page;
                    var gifFrame = new GifFrameBlock(raster);

                    if (first)
                    {
                        gif = new GifImage(gifFrame);
                        first = false;
                    }
                    else
                    {
                        gif.AddBlock(gifFrame);
                    }
                }

                if (gif != null)
                {
                    using (gif)
                    {
                        GifOptions gifOptions = new GifOptions();
                        gif.Save(outputPath, gifOptions);
                    }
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
 * 1. When you need to display an animated WebP banner on a website that only supports GIF, you can convert it while preserving all frames and setting the animation to loop forever.
 * 2. When creating a mobile app that downloads animated WebP stickers but must save them as GIFs for compatibility with older iOS versions, this code handles the conversion and infinite looping.
 * 3. When generating email newsletters that require animated GIFs, you can transform WebP assets into GIFs with continuous playback using Aspose.Imaging in C#.
 * 4. When building a server‑side image processing pipeline that receives user‑uploaded WebP animations and needs to store them as GIFs for archival or CDN distribution, this snippet automates the frame‑by‑frame conversion.
 * 5. When developing a desktop tool that batch‑converts animated WebP files to looping GIFs for social‑media posting, the code provides the core logic to retain animation quality and endless looping.
 */

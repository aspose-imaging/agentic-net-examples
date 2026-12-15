// HOW-TO: Set Custom Frame Delay When Converting Animated WebP to GIF in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\animated.webp";
            string outputPath = "Output\\animated.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (WebPImage webp = (WebPImage)Image.Load(inputPath))
            {
                short frameDelay = 150; // delay in milliseconds
                foreach (var page in webp.Pages)
                {
                    var frame = (WebPFrameBlock)page;
                    frame.Duration = frameDelay;
                }

                GifOptions gifOptions = new GifOptions();
                webp.Save(outputPath, gifOptions);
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
 * 1. When you need to convert an animated WebP file to a GIF and ensure each frame displays for a specific duration, such as 150 ms, to control playback speed.
 * 2. When creating web‑friendly animated GIFs from WebP assets and you must standardize the frame timing for consistent animation across browsers.
 * 3. When processing user‑uploaded animated WebP images in a .NET application and you want to generate GIF previews with a uniform delay per frame.
 * 4. When optimizing animated content for email newsletters, converting WebP to GIF while setting a custom frame delay to meet size and timing requirements.
 * 5. When building a batch conversion tool that extracts frames from animated WebP files and assigns the same delay to all frames before saving as GIFs.
 */

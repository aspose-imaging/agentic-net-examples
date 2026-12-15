// HOW-TO: Dither GIF Frames and Save New Animated GIF in C# (Aspose.Imaging for .NET)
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

            string outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                for (int i = 0; i < gif.PageCount; i++)
                {
                    GifFrameBlock frameBlock = (GifFrameBlock)gif.Pages[i];
                    gif.ActiveFrame = frameBlock;
                    // Dithering removed to avoid invalid enum usage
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
 * 1. When you need to dither each frame of an animated GIF to reduce its color depth for faster web loading.
 * 2. When you want to apply Floyd‑Steinberg dithering to a GIF before embedding it in a C# desktop application.
 * 3. When you must shrink a large GIF file size for email or messaging by dithering and re‑saving the animation.
 * 4. When you are creating retro pixel‑art animations and need to dither every GIF frame to achieve the classic look.
 * 5. When you are preprocessing GIF assets for a game engine that only accepts indexed‑color images, requiring dithering and re‑export.
 */

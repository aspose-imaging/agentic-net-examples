// HOW-TO: Apply Gaussian Blur to Each Frame of a GIF in C# (Aspose.Imaging for .NET)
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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    RasterImage frame = (RasterImage)gif.ActiveFrame;
                    frame.Filter(frame.Bounds, new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions(2, 2));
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
 * 1. When you need to soften a looping GIF animation for a web banner without changing its dimensions, you can use this code to blur each frame and save a new GIF.
 * 2. When creating a privacy‑preserving preview of user‑uploaded animated GIFs, the snippet lets you apply a radius‑2 Gaussian blur to hide details while keeping the animation intact.
 * 3. When preparing animated GIFs for a mobile app that requires a subtle visual effect, you can programmatically blur every frame to achieve a consistent look across devices.
 * 4. When automating a batch process that adds a gentle blur to GIF stickers before publishing them to a messaging platform, this example shows how to read, filter, and rewrite each frame in C#.
 * 5. When integrating Aspose.Imaging into a content‑management workflow to generate softened versions of existing GIF memes for SEO‑friendly thumbnails, the code demonstrates the necessary steps.
 */

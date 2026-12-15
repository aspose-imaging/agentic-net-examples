// HOW-TO: Apply Magic Wand Selection to First Frame of GIF in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;
using Aspose.Imaging.MagicWand;
using Aspose.Imaging.MagicWand.ImageMasks;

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

        try
        {
            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                if (gif.PageCount == 0)
                {
                    Console.Error.WriteLine("The GIF contains no frames.");
                    return;
                }

                gif.ActiveFrame = (GifFrameBlock)gif.Pages[0];

                using (RasterImage frame = (RasterImage)gif.ActiveFrame)
                {
                    MagicWandTool.Select(frame, new MagicWandSettings(10, 10))
                        .Apply();
                }

                string outDir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrWhiteSpace(outDir))
                {
                    Directory.CreateDirectory(outDir);
                }

                gif.Save(outputPath);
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
 * 1. When you need to programmatically isolate a region in the first frame of an animated GIF for further editing or masking.
 * 2. When you want to automate background removal from the initial frame of a GIF before applying effects to the whole animation.
 * 3. When you are building a web service that extracts a specific area from a GIF’s first frame to generate thumbnails or previews.
 * 4. When you need to apply a Magic Wand selection to a GIF frame to create a custom shape mask for compositing with other images.
 * 5. When you are processing user‑uploaded GIFs and must select and preserve a region in the first frame while keeping the original animation intact.
 */

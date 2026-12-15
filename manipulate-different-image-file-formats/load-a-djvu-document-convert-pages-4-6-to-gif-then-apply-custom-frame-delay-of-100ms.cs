// HOW-TO: Convert DjVu Pages 4‑6 to GIF with 100ms Frame Delay in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Djvu;
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;
using Aspose.Imaging.FileFormats.Tiff.Enums;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.djvu";
            string outputPath = "Output\\pages_4_6.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (DjvuImage djvu = (DjvuImage)Image.Load(inputPath))
            {
                GifOptions gifOptions = new GifOptions();
                gifOptions.MultiPageOptions = new MultiPageOptions(new IntRange(3, 5));
                djvu.Save(outputPath, gifOptions);
            }

            using (GifImage gif = (GifImage)Image.Load(outputPath))
            {
                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    gif.ActiveFrame.FrameTime = 100;
                }
                gif.Save(outputPath, new GifOptions());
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
 * 1. When you need to extract pages 4 to 6 from a DjVu document and create an animated GIF for quick web preview.
 * 2. When you want to generate a lightweight GIF animation from scanned DjVu pages while controlling the playback speed with a 100 ms frame delay.
 * 3. When building a document conversion service that converts specific DjVu pages into a GIF and sets a uniform frame interval programmatically in C#.
 * 4. When automating the creation of short GIF loops from DjVu slides for inclusion in presentations or tutorials, ensuring each frame displays for exactly 100 ms.
 * 5. When you must programmatically set a custom frame delay on each frame of a GIF after extracting selected pages from a DjVu file.
 */

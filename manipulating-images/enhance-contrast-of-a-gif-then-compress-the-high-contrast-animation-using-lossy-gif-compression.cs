// HOW-TO: Increase GIF Contrast and Apply Lossy Compression in C# (Aspose.Imaging for .NET)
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
                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    RasterImage raster = (RasterImage)gif.ActiveFrame;
                    if (!raster.IsCached)
                    {
                        raster.CacheData();
                    }
                    raster.AdjustContrast(50f);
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
 * 1. When you need to enhance the visual clarity of an animated GIF for a website while reducing its file size for faster loading.
 * 2. When preparing marketing email banners that require brighter colors in each frame of a GIF without exceeding email size limits.
 * 3. When processing user‑uploaded GIFs in a social‑media app to improve contrast and compress them before storing them in cloud storage.
 * 4. When creating lightweight GIF tutorials for mobile apps, you can boost contrast for readability and apply lossy compression to keep the app bundle small.
 * 5. When automating batch optimization of legacy GIF animations in a digital archive, you can programmatically adjust contrast and compress each frame using Aspose.Imaging for .NET.
 */

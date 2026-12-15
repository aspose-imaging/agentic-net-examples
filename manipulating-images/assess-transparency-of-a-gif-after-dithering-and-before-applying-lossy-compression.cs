// HOW-TO: Check GIF Transparency After Floyd‑Steinberg Dithering In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats.Gif;
using Aspose.Imaging.FileFormats.Gif.Blocks;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.gif";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                bool anyTransparent = false;

                for (int i = 0; i < gif.PageCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];

                    using (RasterImage raster = (RasterImage)gif.ActiveFrame)
                    {
                        raster.Dither(DitheringMethod.FloydSteinbergDithering, 8);

                        int[] pixels = raster.LoadArgb32Pixels(raster.Bounds);

                        foreach (int argb in pixels)
                        {
                            int alpha = (argb >> 24) & 0xFF;
                            if (alpha < 255)
                            {
                                anyTransparent = true;
                                break;
                            }
                        }

                        if (anyTransparent)
                            break;
                    }
                }

                Console.WriteLine(anyTransparent
                    ? "GIF has transparency after dithering."
                    : "GIF is fully opaque after dithering.");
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
 * 1. When you need to verify whether a GIF becomes partially transparent after applying Floyd‑Steinberg dithering before compressing it.
 * 2. When you are processing animated GIF frames and must ensure that no transparent pixels are introduced that could affect rendering on web browsers.
 * 3. When you want to programmatically decide whether to keep or discard a GIF based on its opacity after color reduction.
 * 4. When you are building an image‑optimization pipeline that applies dithering and must detect transparency to choose appropriate lossy compression settings.
 * 5. When you need to debug or audit GIF assets in a C# application to confirm that dithering does not unintentionally add alpha channel data.
 */

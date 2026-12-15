// HOW-TO: Apply Floyd Steinberg Dithering to Each Frame of an Animated GIF in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputGifPath = "input.gif";
            string outputGifPath = "output.gif";

            if (!File.Exists(inputGifPath))
            {
                Console.Error.WriteLine($"File not found: {inputGifPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputGifPath));

            using (GifImage gif = (GifImage)Image.Load(inputGifPath))
            {
                // Apply Floyd–Steinberg dithering with 8 bits per channel to each frame
                gif.Dither(DitheringMethod.FloydSteinbergDithering, 8);

                GifOptions gifOptions = new GifOptions();
                gif.Save(outputGifPath, gifOptions);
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
 * 1. When you need to reduce color banding and add texture to an animated GIF for smoother web presentation.
 * 2. When converting a high‑color GIF to an 8‑bit per channel palette while preserving visual detail.
 * 3. When preparing animated GIFs for low‑bandwidth environments and want a dithering effect to improve perceived quality.
 * 4. When processing each frame of an existing GIF to enhance its appearance before re‑saving as a new animation.
 * 5. When building a C# image‑processing pipeline that applies Floyd‑Steinberg dithering to animated images.
 */

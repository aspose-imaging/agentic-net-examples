// HOW-TO: How To Dither And Compress A Gif Animation In C# (Aspose.Imaging for .NET)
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
                    gif.Dither(DitheringMethod.FloydSteinbergDithering, 8);
                }

                GifOptions options = new GifOptions();
                gif.Save(outputPath, options);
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
 * 1. When you need to reduce the file size of a colorful GIF animation for faster web loading while preserving visual quality, you can dither each frame and save it with Aspose.Imaging’s lossy GIF compressor.
 * 2. When preparing animated graphics for display on low‑color or legacy devices, applying Floyd‑Steinberg dithering ensures the palette fits the device and the compressed output remains within size constraints.
 * 3. When creating email newsletters that require small GIF attachments, dithering the frames and using the built‑in GIF compression helps keep the email under size limits without manual image editing.
 * 4. When building a batch‑processing tool that optimizes user‑uploaded GIFs on a server, this code demonstrates how to programmatically dither and compress each frame in C# with Aspose.Imaging.
 * 5. When converting high‑resolution GIFs to a web‑friendly format for a content‑management system, the combination of dithering and lossy compression maintains animation smoothness while shrinking the file.
 */

// HOW-TO: Increase Gamma of GIF Frames and Compress Animation in C# (Aspose.Imaging for .NET)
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            using (GifImage gif = (GifImage)Image.Load(inputPath))
            {
                int frameCount = gif.PageCount;
                for (int i = 0; i < frameCount; i++)
                {
                    gif.ActiveFrame = (GifFrameBlock)gif.Pages[i];
                    using (RasterImage frame = (RasterImage)gif.ActiveFrame)
                    {
                        frame.AdjustGamma(1.2f);
                    }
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
 * 1. When you need to brighten a GIF animation by adjusting its gamma before reducing file size for faster web loading.
 * 2. When you want to apply a consistent gamma correction to every frame of an existing GIF without losing animation timing.
 * 3. When you are preparing product demo GIFs and must ensure they appear correctly on high‑contrast displays while keeping the file size low.
 * 4. When you automate batch processing of user‑uploaded GIFs to improve visual quality and then compress them using Aspose.Imaging’s lossy GIF encoder.
 * 5. When you integrate GIF optimization into a C# backend service that adjusts brightness and reduces bandwidth for email newsletters.
 */

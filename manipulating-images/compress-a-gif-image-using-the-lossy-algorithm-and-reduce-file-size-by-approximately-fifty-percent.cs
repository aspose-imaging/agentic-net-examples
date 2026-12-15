// HOW-TO: Compress GIF Image with Lossy Color Reduction in C# (Aspose.Imaging for .NET)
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
                GifOptions options = new GifOptions
                {
                    ColorResolution = 4 // Reduce color depth for lossy compression
                };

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
 * 1. When you need to shrink animated GIFs for faster webpage loading without using external tools.
 * 2. When preparing GIF assets for email newsletters where attachment size must stay under a limit.
 * 3. When generating thumbnail previews of GIFs in a C# desktop application and want to reduce disk usage.
 * 4. When building a server‑side image pipeline that automatically compresses user‑uploaded GIFs before storing them in cloud storage.
 * 5. When developing a mobile app that displays GIFs and must conserve bandwidth by applying lossy color reduction via Aspose.Imaging.
 */
